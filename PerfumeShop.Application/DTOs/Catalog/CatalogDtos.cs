using PerfumeShop.Domain.Enums;

namespace PerfumeShop.Application.DTOs.Catalog;

public sealed class BrandDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
}

public sealed class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class PerfumeCardDto
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int VolumeMl { get; set; }
    public GenderType Gender { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string VerifiedImageUrl { get; set; } = string.Empty;
    public string BrandLogoUrl { get; set; } = string.Empty;
    public IReadOnlyCollection<string> Seasons { get; set; } = Array.Empty<string>();
    public double AverageRating { get; set; }
    public bool IsFavorite { get; set; }
}

public sealed class PerfumeDetailsDto : PerfumeCardDto
{
    public Guid BrandId { get; set; }
    public Guid CategoryId { get; set; }
    public string Description { get; set; } = string.Empty;
    public IReadOnlyCollection<string> TopNotes { get; set; } = Array.Empty<string>();
    public IReadOnlyCollection<string> MiddleNotes { get; set; } = Array.Empty<string>();
    public IReadOnlyCollection<string> BaseNotes { get; set; } = Array.Empty<string>();
    public string Longevity { get; set; } = string.Empty;
    public string Sillage { get; set; } = string.Empty;
    public string Occasion { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class PerfumeUpsertRequest
{
    public string Name { get; set; } = string.Empty;
    public Guid BrandId { get; set; }
    public Guid CategoryId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int VolumeMl { get; set; }
    public GenderType Gender { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public IReadOnlyCollection<string> TopNotes { get; set; } = Array.Empty<string>();
    public IReadOnlyCollection<string> MiddleNotes { get; set; } = Array.Empty<string>();
    public IReadOnlyCollection<string> BaseNotes { get; set; } = Array.Empty<string>();
    public IReadOnlyCollection<string> Seasons { get; set; } = Array.Empty<string>();
    public string Longevity { get; set; } = string.Empty;
    public string Sillage { get; set; } = string.Empty;
    public string Occasion { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
}

public sealed class BrandRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
}

public sealed class CategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
