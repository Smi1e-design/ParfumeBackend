using PerfumeShop.Application.DTOs.Catalog;
using PerfumeShop.Domain.Entities;
using System.Text;

namespace PerfumeShop.Infrastructure.Services;

internal static class ServiceHelpers
{
    internal sealed record PerfumeSlugSource(Guid Id, string Name, string Brand, DateTime CreatedAt);

    public static IReadOnlyCollection<string> SplitCsv(string value) =>
        value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public static string JoinCsv(IEnumerable<string> values) =>
        string.Join(", ", values.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));

    public static IReadOnlyDictionary<Guid, string> BuildPerfumeSlugMap(IEnumerable<PerfumeSlugSource> perfumes)
    {
        var orderedPerfumes = perfumes
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .ToList();

        var slugMap = new Dictionary<Guid, string>(orderedPerfumes.Count);
        var groups = orderedPerfumes.GroupBy(x => BuildPerfumeSlugBase(x.Brand, x.Name), StringComparer.Ordinal);

        foreach (var group in groups)
        {
            var index = 1;
            foreach (var perfume in group)
            {
                slugMap[perfume.Id] = index == 1 ? group.Key : $"{group.Key}-{index}";
                index++;
            }
        }

        return slugMap;
    }

    public static IReadOnlyDictionary<Guid, string> BuildPerfumeSlugMap(IEnumerable<Perfume> perfumes) =>
        BuildPerfumeSlugMap(
            perfumes.Select(x => new PerfumeSlugSource(
                x.Id,
                x.Name,
                x.Brand?.Name ?? string.Empty,
                x.CreatedAt)));

    public static string BuildPerfumeSlugBase(string? brand, string? perfumeName)
    {
        if (string.IsNullOrWhiteSpace(perfumeName))
        {
            return "perfume";
        }

        var trimmedBrand = brand?.Trim() ?? string.Empty;
        var trimmedPerfumeName = perfumeName.Trim();
        var fullName = !string.IsNullOrWhiteSpace(trimmedBrand)
            && !trimmedPerfumeName.StartsWith(trimmedBrand, StringComparison.OrdinalIgnoreCase)
            ? $"{trimmedBrand} {trimmedPerfumeName}"
            : trimmedPerfumeName;

        return NormalizeSlugSegment(fullName);
    }

    public static PerfumeCardDto ToCardDto(Perfume perfume, Guid? currentUserId, string slug) =>
        new()
        {
            Id = perfume.Id,
            Slug = slug,
            Name = perfume.Name,
            Brand = perfume.Brand?.Name ?? string.Empty,
            Category = perfume.Category?.Name ?? string.Empty,
            Price = perfume.Price,
            VolumeMl = perfume.VolumeMl,
            Gender = perfume.Gender,
            ImageUrl = perfume.ImageUrl,
            ThumbnailUrl = perfume.ThumbnailUrl,
            VerifiedImageUrl = perfume.VerifiedImageUrl,
            BrandLogoUrl = perfume.Brand?.LogoUrl ?? string.Empty,
            Seasons = SplitCsv(perfume.Seasons),
            AverageRating = perfume.Ratings.Count == 0 ? 0 : Math.Round(perfume.Ratings.Average(x => x.Value), 1),
            IsFavorite = currentUserId.HasValue && perfume.Favorites.Any(x => x.UserId == currentUserId)
        };

    public static PerfumeDetailsDto ToDetailsDto(Perfume perfume, Guid? currentUserId, string slug)
    {
        var card = ToCardDto(perfume, currentUserId, slug);
        return new PerfumeDetailsDto
        {
            Id = card.Id,
            Slug = card.Slug,
            Name = card.Name,
            Brand = card.Brand,
            Category = card.Category,
            BrandId = perfume.BrandId,
            CategoryId = perfume.CategoryId,
            Price = card.Price,
            VolumeMl = card.VolumeMl,
            Gender = card.Gender,
            ImageUrl = card.ImageUrl,
            ThumbnailUrl = card.ThumbnailUrl,
            VerifiedImageUrl = card.VerifiedImageUrl,
            BrandLogoUrl = card.BrandLogoUrl,
            Seasons = card.Seasons,
            AverageRating = card.AverageRating,
            IsFavorite = card.IsFavorite,
            Description = perfume.Description,
            TopNotes = SplitCsv(perfume.TopNotes),
            MiddleNotes = SplitCsv(perfume.MiddleNotes),
            BaseNotes = SplitCsv(perfume.BaseNotes),
            Longevity = perfume.Longevity,
            Sillage = perfume.Sillage,
            Occasion = perfume.Occasion,
            StockQuantity = perfume.StockQuantity,
            CreatedAt = perfume.CreatedAt
        };
    }

    public static string NormalizeSlugSegment(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "perfume";
        }

        var builder = new StringBuilder(value.Length);
        var lastWasSeparator = false;

        foreach (var character in value.ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(character))
            {
                builder.Append(character);
                lastWasSeparator = false;
                continue;
            }

            if (lastWasSeparator)
            {
                continue;
            }

            builder.Append('-');
            lastWasSeparator = true;
        }

        return builder.ToString().Trim('-') switch
        {
            { Length: > 0 } slug => slug,
            _ => "perfume"
        };
    }
}
