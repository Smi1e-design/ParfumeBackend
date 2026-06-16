using PerfumeShop.Domain.Common;
using PerfumeShop.Domain.Enums;

namespace PerfumeShop.Domain.Entities;

public sealed class Perfume : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid BrandId { get; set; }
    public Guid CategoryId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int VolumeMl { get; set; }
    public GenderType Gender { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string VerifiedImageUrl { get; set; } = string.Empty;
    public string TopNotes { get; set; } = string.Empty;
    public string MiddleNotes { get; set; } = string.Empty;
    public string BaseNotes { get; set; } = string.Empty;
    public string Seasons { get; set; } = string.Empty;
    public string Longevity { get; set; } = string.Empty;
    public string Sillage { get; set; } = string.Empty;
    public string Occasion { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Brand? Brand { get; set; }
    public Category? Category { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
