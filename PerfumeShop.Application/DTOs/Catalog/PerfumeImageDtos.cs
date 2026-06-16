namespace PerfumeShop.Application.DTOs.Catalog;

public sealed class PerfumeImageCacheDto
{
    public string Brand { get; set; } = string.Empty;
    public string PerfumeName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string VerifiedImageUrl { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public bool Verified { get; set; }
}
