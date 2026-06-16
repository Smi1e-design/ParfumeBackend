using System.IO;

namespace PerfumeShop.Infrastructure.Services;

internal static class ProductImageCatalog
{
    internal sealed record CuratedPerfumeImage(string Brand, string PerfumeName, string ImageUrl, string Source, bool Verified);

    private static readonly IReadOnlyDictionary<string, string> BrandAliases =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Parfumes De Marly"] = "Parfums de Marly",
            ["Parfums De Marly"] = "Parfums de Marly",
            ["Jean Poul Guitlier"] = "Jean Paul Gaultier"
        };

    private static readonly IReadOnlyDictionary<string, string> PerfumeAliases =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Parfums de Marly|Altair"] = "Althair",
            ["Jean Paul Gaultier|La male"] = "Le Male"
        };

    private static readonly IReadOnlyDictionary<string, string> OfficialBrandDomains =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Armani"] = "armanibeauty.com",
            ["Burberry"] = "burberry.com",
            ["Calvin Klein"] = "calvinklein.us",
            ["Carolina Herrera"] = "carolinaherrera.com",
            ["Chanel"] = "chanel.com",
            ["Creed"] = "creedboutique.com",
            ["Dior"] = "dior.com",
            ["Dolce & Gabbana"] = "dolcegabbana.com",
            ["Givenchy"] = "givenchybeauty.com",
            ["Gucci"] = "gucci.com",
            ["Hugo Boss"] = "hugoboss.com",
            ["Jean Paul Gaultier"] = "jeanpaulgaultier.com",
            ["Lacoste"] = "lacoste.com",
            ["Montblanc"] = "montblanc.com",
            ["Paco Rabanne"] = "rabanne.com",
            ["Parfums de Marly"] = "parfums-de-marly.com",
            ["Prada"] = "prada-beauty.com",
            ["Tom Ford"] = "tomfordbeauty.com",
            ["Valentino"] = "valentino-beauty.us",
            ["Versace"] = "versace.com",
            ["Yves Saint Laurent"] = "yslbeautyus.com"
        };

    private static readonly IReadOnlyDictionary<string, CuratedPerfumeImage> CuratedPerfumeImages =
        new Dictionary<string, CuratedPerfumeImage>(StringComparer.OrdinalIgnoreCase)
        {
            [BuildPerfumeKey("Parfums de Marly", "Althair")] = new(
                "Parfums de Marly",
                "Althair",
                "https://parfums-de-marly.com/cdn/shop/files/ALTHAIR-PERFUME-75-PACK1-1X1_CENTERED_8e536321-9220-4ece-91fd-de6b13f6896d.png?v=1759501405&width=1445",
                "official:parfums-de-marly.com",
                true),
            [BuildPerfumeKey("Armani", "Armani Noir Absolu")] = new(
                "Armani",
                "Armani Noir Absolu",
                "/images/perfumes/armani-noir-absolu.svg",
                "local:images/perfumes/armani-noir-absolu.svg",
                true),
            [BuildPerfumeKey("Armani", "Armani Lumiere Signature")] = new(
                "Armani",
                "Armani Lumiere Signature",
                "/images/perfumes/armani-lumiere-signature.svg",
                "local:images/perfumes/armani-lumiere-signature.svg",
                true),
            [BuildPerfumeKey("Armani", "Armani Aurum Elixir")] = new(
                "Armani",
                "Armani Aurum Elixir",
                "/images/perfumes/armani-aurum-elixir.svg",
                "local:images/perfumes/armani-aurum-elixir.svg",
                true),
            [BuildPerfumeKey("Armani", "Armani Silk Absolu")] = new(
                "Armani",
                "Armani Silk Absolu",
                "/images/perfumes/armani-silk-absolu.svg",
                "local:images/perfumes/armani-silk-absolu.svg",
                true),
            [BuildPerfumeKey("Jean Paul Gaultier", "Le Male")] = new(
                "Jean Paul Gaultier",
                "Le Male",
                "https://medias.jeanpaulgaultier.com/cdn-cgi/image/width%3D3840%2Cquality%3D90%2Cformat%3Davif/medias/sys_master/images/hd3/h4c/10688839483422/flacon-pdp-le-male-edt-jean-paul-gaultier/flacon-pdp-le-male-edt-jean-paul-gaultier.png",
                "official:jeanpaulgaultier.com",
                true)
        };

    private static readonly HashSet<string> SeedPrefixes = new(StringComparer.OrdinalIgnoreCase)
    {
        "Velvet",
        "Noir",
        "Lumiere",
        "Aurum",
        "Silk",
        "Midnight"
    };

    private static readonly HashSet<string> SeedSuffixes = new(StringComparer.OrdinalIgnoreCase)
    {
        "Essence",
        "Elixir",
        "Reserve",
        "Absolu",
        "Veil",
        "Signature"
    };

    public static string GetCanonicalBrandName(string brand) =>
        BrandAliases.TryGetValue(brand.Trim(), out var canonicalBrand)
            ? canonicalBrand
            : brand.Trim();

    public static string GetCanonicalPerfumeName(string brand, string perfumeName)
    {
        var canonicalBrand = GetCanonicalBrandName(brand);
        var trimmedPerfumeName = perfumeName.Trim();

        if (PerfumeAliases.TryGetValue($"{canonicalBrand}|{trimmedPerfumeName}", out var alias))
        {
            return alias;
        }

        if (trimmedPerfumeName.StartsWith(brand.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            var suffix = trimmedPerfumeName[brand.Trim().Length..].Trim();
            if (PerfumeAliases.TryGetValue($"{canonicalBrand}|{suffix}", out alias))
            {
                return alias;
            }
        }

        return trimmedPerfumeName;
    }

    public static string GetBrandLogoUrl(string brand)
    {
        var canonicalBrand = GetCanonicalBrandName(brand);
        var slug = ServiceHelpers.NormalizeSlugSegment(canonicalBrand);
        return $"/images/brands/{slug}.svg";
    }

    public static string GetPreferredBrandLogoUrl(string brand, string? currentBrandLogoUrl) =>
        string.IsNullOrWhiteSpace(brand)
            ? currentBrandLogoUrl?.Trim() ?? string.Empty
            : GetBrandLogoUrl(brand);

    public static string GetOfficialBrandDomain(string brand)
    {
        var canonicalBrand = GetCanonicalBrandName(brand);
        return OfficialBrandDomains.TryGetValue(canonicalBrand, out var domain)
            ? domain
            : string.Empty;
    }

    public static string GetStableImageUrl(string brand, string perfumeName, string? currentImageUrl)
    {
        if (HasPreferredImageUrl(currentImageUrl))
        {
            return currentImageUrl!.Trim();
        }

        return GetLocalPerfumeImageUrl(brand, perfumeName);
    }

    public static string GetPreferredCatalogImageUrl(string brand, string perfumeName, string? currentImageUrl)
    {
        if (HasPreferredImageUrl(currentImageUrl))
        {
            return currentImageUrl!.Trim();
        }

        if (TryGetCuratedImage(brand, perfumeName, out var curatedImage))
        {
            return curatedImage.ImageUrl;
        }

        return GetLocalPerfumeImageUrl(brand, perfumeName);
    }

    public static string GetExactImageUrl(string productName, string? currentImageUrl = null)
    {
        if (string.IsNullOrWhiteSpace(productName))
        {
            return string.Empty;
        }

        return currentImageUrl?.Trim() ?? string.Empty;
    }

    public static bool TryGetCuratedImage(string brand, string perfumeName, out CuratedPerfumeImage image)
    {
        var canonicalBrand = GetCanonicalBrandName(brand);
        var canonicalPerfumeName = GetCanonicalPerfumeName(brand, perfumeName);
        return CuratedPerfumeImages.TryGetValue(BuildPerfumeKey(canonicalBrand, canonicalPerfumeName), out image!);
    }

    public static IReadOnlyCollection<CuratedPerfumeImage> GetVerifiedCatalogEntries() =>
        CuratedPerfumeImages.Values
            .DistinctBy(x => BuildPerfumeKey(x.Brand, x.PerfumeName))
            .ToList();

    public static bool IsSeedGeneratedName(string brand, string perfumeName)
    {
        if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(perfumeName))
        {
            return false;
        }

        var trimmedName = perfumeName.Trim();
        if (!trimmedName.StartsWith(brand.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var suffix = trimmedName[brand.Trim().Length..].Trim();
        var parts = suffix.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return parts.Length == 2
            && SeedPrefixes.Contains(parts[0])
            && SeedSuffixes.Contains(parts[1]);
    }

    public static bool IsRejectedImageUrl(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return false;
        }

        var normalizedUrl = imageUrl.Trim();
        return normalizedUrl.Contains("images.unsplash.com", StringComparison.OrdinalIgnoreCase)
            || normalizedUrl.Contains("source.unsplash.com", StringComparison.OrdinalIgnoreCase)
            || normalizedUrl.Contains("logo.clearbit.com", StringComparison.OrdinalIgnoreCase)
            || normalizedUrl.Contains("/images/brands/", StringComparison.OrdinalIgnoreCase)
            || normalizedUrl.StartsWith("data:image", StringComparison.OrdinalIgnoreCase);
    }

    public static bool HasPreferredImageUrl(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return false;
        }

        var normalizedUrl = imageUrl.Trim();
        return IsSafeLocalAssetUrl(normalizedUrl) || !IsRejectedImageUrl(normalizedUrl);
    }

    public static bool IsExactNameMatchedUrl(string productName, string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return false;
        }

        var imagePath = imageUrl.Trim();
        var queryIndex = imagePath.IndexOfAny(['?', '#']);
        if (queryIndex >= 0)
        {
            imagePath = imagePath[..queryIndex];
        }

        var fileName = Path.GetFileNameWithoutExtension(imagePath);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return false;
        }

        return string.Equals(fileName, ServiceHelpers.NormalizeSlugSegment(productName), StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsSafeLocalAssetUrl(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return false;
        }

        return imageUrl.StartsWith("/images/perfumes/", StringComparison.OrdinalIgnoreCase)
            || imageUrl.StartsWith("/images/products/", StringComparison.OrdinalIgnoreCase);
    }

    public static string GetLocalPerfumeImageUrl(string brand, string perfumeName)
    {
        var slug = ServiceHelpers.BuildPerfumeSlugBase(GetCanonicalBrandName(brand), GetCanonicalPerfumeName(brand, perfumeName));
        return $"/images/perfumes/{slug}.svg";
    }

    private static string BuildPerfumeKey(string brand, string perfumeName) =>
        $"{brand.Trim()}|{perfumeName.Trim()}";
}
