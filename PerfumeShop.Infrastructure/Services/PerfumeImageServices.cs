using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using PerfumeShop.Application.Common.Exceptions;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.DTOs.Catalog;
using PerfumeShop.Domain.Entities;
using PerfumeShop.Infrastructure.Persistence;

namespace PerfumeShop.Infrastructure.Services;

public sealed class PerfumeImageService(
    PerfumeShopDbContext dbContext,
    HttpClient httpClient) : IPerfumeImageService
{
    private static readonly string[] RetailerDomains =
    [
        "sephora.com",
        "harrods.com",
        "selfridges.com",
        "bloomingdales.com",
        "nordstrom.com",
        "neimanmarcus.com"
    ];

    public async Task<PerfumeImageCacheDto> ResolveAsync(Guid perfumeId, CancellationToken cancellationToken = default)
    {
        var results = await EnsureResolvedForPerfumesAsync([perfumeId], cancellationToken);
        return results.TryGetValue(perfumeId, out var cache)
            ? cache
            : throw new AppException("Perfume not found.", 404);
    }

    public async Task<IReadOnlyCollection<PerfumeImageCacheDto>> ResolveAllAsync(CancellationToken cancellationToken = default)
    {
        var perfumeIds = await dbContext.Perfumes
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var result = await EnsureResolvedForPerfumesAsync(perfumeIds, cancellationToken);
        return result.Values.ToList();
    }

    public async Task<IReadOnlyDictionary<Guid, PerfumeImageCacheDto>> EnsureResolvedForPerfumesAsync(IReadOnlyCollection<Guid> perfumeIds, CancellationToken cancellationToken = default)
    {
        if (perfumeIds.Count == 0)
        {
            return new Dictionary<Guid, PerfumeImageCacheDto>();
        }

        var perfumes = await dbContext.Perfumes
            .Include(x => x.Brand)
            .Where(x => perfumeIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        var result = new Dictionary<Guid, PerfumeImageCacheDto>(perfumes.Count);

        foreach (var perfume in perfumes)
        {
            var cache = await ResolveForPerfumeAsync(perfume, cancellationToken);
            result[perfume.Id] = cache;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return result;
    }

    private async Task<PerfumeImageCacheDto> ResolveForPerfumeAsync(Perfume perfume, CancellationToken cancellationToken)
    {
        var brand = perfume.Brand?.Name?.Trim() ?? string.Empty;
        var perfumeName = perfume.Name.Trim();

        var cache = await dbContext.PerfumeImageCaches
            .FirstOrDefaultAsync(x => x.Brand == brand && x.PerfumeName == perfumeName, cancellationToken);

        if (cache is not null && !HasUpdatedImageUrl(perfume.ImageUrl, cache.ImageUrl) && ShouldReuseCachedResult(cache))
        {
            perfume.ImageUrl = cache.ImageUrl;
            perfume.ThumbnailUrl = cache.ThumbnailUrl;
            perfume.VerifiedImageUrl = cache.VerifiedImageUrl;
            return ToDto(cache);
        }

        var resolution = await ResolveImageAsync(brand, perfumeName, perfume.ImageUrl, cancellationToken);

        var isNewCache = cache is null;
        cache ??= new PerfumeImageCache
        {
            Brand = brand,
            PerfumeName = perfumeName,
            CreatedAt = DateTime.UtcNow
        };

        cache.ImageUrl = resolution.ImageUrl;
        cache.ThumbnailUrl = resolution.ThumbnailUrl;
        cache.VerifiedImageUrl = resolution.VerifiedImageUrl;
        cache.Source = resolution.Source;
        cache.Verified = resolution.Verified;

        if (isNewCache)
        {
            await dbContext.PerfumeImageCaches.AddAsync(cache, cancellationToken);
        }

        perfume.ImageUrl = resolution.ImageUrl;
        perfume.ThumbnailUrl = resolution.ThumbnailUrl;
        perfume.VerifiedImageUrl = resolution.VerifiedImageUrl;
        return ToDto(cache);
    }

    private async Task<ResolvedPerfumeImage> ResolveImageAsync(
        string brand,
        string perfumeName,
        string? currentImageUrl,
        CancellationToken cancellationToken)
    {
        var canonicalBrand = ProductImageCatalog.GetCanonicalBrandName(brand);
        var canonicalPerfumeName = ProductImageCatalog.GetCanonicalPerfumeName(brand, perfumeName);
        var isSeedGeneratedName = ProductImageCatalog.IsSeedGeneratedName(brand, perfumeName);

        if (ProductImageCatalog.IsSafeLocalAssetUrl(currentImageUrl))
        {
            var localImageUrl = currentImageUrl!.Trim();
            return new ResolvedPerfumeImage(localImageUrl, localImageUrl, localImageUrl, "local_perfume_asset", true);
        }

        if (!string.IsNullOrWhiteSpace(currentImageUrl)
            && !ProductImageCatalog.IsRejectedImageUrl(currentImageUrl)
            && await IsValidImageUrlAsync(currentImageUrl.Trim(), cancellationToken))
        {
            var imageUrl = currentImageUrl.Trim();
            return new ResolvedPerfumeImage(imageUrl, imageUrl, imageUrl, "existing_image", true);
        }

        if (ProductImageCatalog.TryGetCuratedImage(brand, perfumeName, out var curatedImage))
        {
            return new ResolvedPerfumeImage(
                curatedImage.ImageUrl,
                curatedImage.ImageUrl,
                curatedImage.ImageUrl,
                curatedImage.Source,
                curatedImage.Verified);
        }

        if (isSeedGeneratedName)
        {
            var localImageUrl = ProductImageCatalog.GetLocalPerfumeImageUrl(brand, perfumeName);
            return new ResolvedPerfumeImage(localImageUrl, localImageUrl, localImageUrl, "generated_local_asset", true);
        }

        foreach (var domain in BuildPriorityDomains(brand))
        {
            var resultPages = await SearchResultPagesAsync(BuildSearchQuery(canonicalBrand, canonicalPerfumeName), domain, cancellationToken);
            foreach (var pageUrl in resultPages)
            {
                var pageHtml = await TryFetchTextAsync(pageUrl, cancellationToken);
                if (string.IsNullOrWhiteSpace(pageHtml) || !MatchesPerfumeIdentity(pageUrl, pageHtml, canonicalBrand, canonicalPerfumeName))
                {
                    continue;
                }

                foreach (var imageUrl in ExtractImageCandidates(pageUrl, pageHtml))
                {
                    if (IsLikelyGenericImage(imageUrl)
                        || ProductImageCatalog.IsRejectedImageUrl(imageUrl))
                    {
                        continue;
                    }

                    if (await IsValidImageUrlAsync(imageUrl, cancellationToken))
                    {
                        return new ResolvedPerfumeImage(imageUrl, imageUrl, imageUrl, ShortenSource(pageUrl), true);
                    }
                }
            }
        }

        return new ResolvedPerfumeImage(string.Empty, string.Empty, string.Empty, "missing_exact_image", false);
    }

    private static bool ShouldReuseCachedResult(PerfumeImageCache cache)
    {
        if (cache.Verified)
        {
            return ProductImageCatalog.IsSafeLocalAssetUrl(cache.ImageUrl)
                || !ProductImageCatalog.IsRejectedImageUrl(cache.ImageUrl);
        }

        return string.Equals(cache.Source, "missing_exact_image", StringComparison.OrdinalIgnoreCase)
            || string.Equals(cache.Source, "seed_name_without_verified_photo", StringComparison.OrdinalIgnoreCase);
    }

    private static bool HasUpdatedImageUrl(string? currentImageUrl, string? cachedImageUrl) =>
        !string.IsNullOrWhiteSpace(currentImageUrl)
        && !string.Equals(currentImageUrl.Trim(), cachedImageUrl?.Trim() ?? string.Empty, StringComparison.Ordinal);

    private static string BuildSearchQuery(string brand, string perfumeName)
    {
        var exactName = perfumeName.StartsWith(brand, StringComparison.OrdinalIgnoreCase)
            ? perfumeName
            : $"{brand} {perfumeName}";

        return $"{exactName} perfume bottle";
    }

    private static IReadOnlyCollection<string> BuildPriorityDomains(string brand)
    {
        var domains = new List<string>();
        var officialDomain = ProductImageCatalog.GetOfficialBrandDomain(brand);

        if (!string.IsNullOrWhiteSpace(officialDomain))
        {
            domains.Add(officialDomain);
        }

        domains.AddRange(RetailerDomains);
        return domains.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    private async Task<IReadOnlyCollection<string>> SearchResultPagesAsync(string query, string domain, CancellationToken cancellationToken)
    {
        var encodedQuery = Uri.EscapeDataString($"{query} site:{domain}");
        var searchUrl = $"https://duckduckgo.com/html/?q={encodedQuery}";
        var html = await TryFetchTextAsync(searchUrl, cancellationToken);

        if (string.IsNullOrWhiteSpace(html))
        {
            return Array.Empty<string>();
        }

        var matches = Regex.Matches(html, "uddg=([^\"&]+)", RegexOptions.IgnoreCase);
        var urls = new List<string>();

        foreach (Match match in matches)
        {
            var raw = WebUtility.UrlDecode(match.Groups[1].Value);
            if (!Uri.TryCreate(raw, UriKind.Absolute, out var uri))
            {
                continue;
            }

            if (!uri.Host.Contains(domain, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            urls.Add(uri.ToString());
            if (urls.Count >= 2)
            {
                break;
            }
        }

        return urls.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    private async Task<string?> TryFetchTextAsync(string url, CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.UserAgent.ParseAdd("PerfumeShopBot/1.0");
            request.Headers.Accept.ParseAdd("text/html,application/xhtml+xml");
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(6));

            using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeoutCts.Token);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var mediaType = response.Content.Headers.ContentType?.MediaType ?? string.Empty;
            if (!mediaType.Contains("html", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return await response.Content.ReadAsStringAsync(cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    private static bool MatchesPerfumeIdentity(string pageUrl, string pageHtml, string brand, string perfumeName)
    {
        var searchable = $"{pageUrl} {pageHtml}";
        var tokens = GetMeaningfulTokens($"{brand} {perfumeName}");

        return tokens.All(token => searchable.Contains(token, StringComparison.OrdinalIgnoreCase));
    }

    private static IReadOnlyCollection<string> ExtractImageCandidates(string pageUrl, string pageHtml)
    {
        var urls = new List<string>();
        var patterns = new[]
        {
            "<meta[^>]+property=[\"']og:image[\"'][^>]+content=[\"']([^\"']+)[\"']",
            "<meta[^>]+name=[\"']twitter:image[\"'][^>]+content=[\"']([^\"']+)[\"']",
            "<link[^>]+rel=[\"']image_src[\"'][^>]+href=[\"']([^\"']+)[\"']",
            "\"image\"\\s*:\\s*\"([^\"]+)\"",
            "\"image\"\\s*:\\s*\\[\\s*\"([^\"]+)\""
        };

        foreach (var pattern in patterns)
        {
            foreach (Match match in Regex.Matches(pageHtml, pattern, RegexOptions.IgnoreCase))
            {
                var candidate = WebUtility.HtmlDecode(match.Groups[1].Value.Trim());
                if (string.IsNullOrWhiteSpace(candidate))
                {
                    continue;
                }

                if (!Uri.TryCreate(candidate, UriKind.Absolute, out var absolute)
                    && Uri.TryCreate(new Uri(pageUrl), candidate, out absolute))
                {
                    candidate = absolute.ToString();
                }

                urls.Add(candidate);
            }
        }

        return urls.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static bool IsLikelyGenericImage(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return true;
        }

        return imageUrl.Contains("logo", StringComparison.OrdinalIgnoreCase)
            || imageUrl.Contains("icon", StringComparison.OrdinalIgnoreCase)
            || imageUrl.Contains("placeholder", StringComparison.OrdinalIgnoreCase)
            || imageUrl.Contains("sprite", StringComparison.OrdinalIgnoreCase);
    }

    private async Task<bool> IsValidImageUrlAsync(string imageUrl, CancellationToken cancellationToken)
    {
        try
        {
            using var headRequest = new HttpRequestMessage(HttpMethod.Head, imageUrl);
            headRequest.Headers.UserAgent.ParseAdd("PerfumeShopBot/1.0");
            using var headTimeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            headTimeoutCts.CancelAfter(TimeSpan.FromSeconds(6));
            using var headResponse = await httpClient.SendAsync(headRequest, HttpCompletionOption.ResponseHeadersRead, headTimeoutCts.Token);
            if (IsSuccessfulImageResponse(headResponse))
            {
                return true;
            }
        }
        catch
        {
        }

        try
        {
            using var getRequest = new HttpRequestMessage(HttpMethod.Get, imageUrl);
            getRequest.Headers.UserAgent.ParseAdd("PerfumeShopBot/1.0");
            using var getTimeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            getTimeoutCts.CancelAfter(TimeSpan.FromSeconds(6));
            using var getResponse = await httpClient.SendAsync(getRequest, HttpCompletionOption.ResponseHeadersRead, getTimeoutCts.Token);
            return IsSuccessfulImageResponse(getResponse);
        }
        catch
        {
            return false;
        }
    }

    private static bool IsSuccessfulImageResponse(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        var mediaType = response.Content.Headers.ContentType?.MediaType ?? string.Empty;
        return mediaType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);
    }

    private static IReadOnlyCollection<string> GetMeaningfulTokens(string value) =>
        value.Split([' ', '-', '&', '/', ',', '.', ':'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(token => token.Length >= 3)
            .Select(token => token.ToLowerInvariant())
            .Distinct()
            .ToList();

    private static string ShortenSource(string value, string fallback = "")
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return fallback;
        }

        return value.Length <= 240 ? value : value[..240];
    }

    private static PerfumeImageCacheDto ToDto(PerfumeImageCache cache) =>
        new()
        {
            Brand = cache.Brand,
            PerfumeName = cache.PerfumeName,
            ImageUrl = cache.ImageUrl,
            ThumbnailUrl = cache.ThumbnailUrl,
            VerifiedImageUrl = cache.VerifiedImageUrl,
            Source = cache.Source,
            Verified = cache.Verified
        };

    private sealed record ResolvedPerfumeImage(string ImageUrl, string ThumbnailUrl, string VerifiedImageUrl, string Source, bool Verified);
}
