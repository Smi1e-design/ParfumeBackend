namespace PerfumeShop.Application.DTOs.Favorites;

public sealed class FavoriteDto
{
    public Guid Id { get; set; }
    public Guid PerfumeId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string PerfumeName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string VerifiedImageUrl { get; set; } = string.Empty;
    public string BrandLogoUrl { get; set; } = string.Empty;
}
