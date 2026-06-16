namespace PerfumeShop.Application.DTOs.Cart;

public sealed class CartItemRequest
{
    public Guid PerfumeId { get; set; }
    public int Quantity { get; set; }
}

public sealed class CartItemDto
{
    public Guid Id { get; set; }
    public Guid PerfumeId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string PerfumeName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string VerifiedImageUrl { get; set; } = string.Empty;
    public string BrandLogoUrl { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
}

public sealed class CartDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public IReadOnlyCollection<CartItemDto> Items { get; set; } = Array.Empty<CartItemDto>();
    public decimal TotalPrice { get; set; }
}
