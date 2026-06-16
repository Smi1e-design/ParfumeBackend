using PerfumeShop.Domain.Common;

namespace PerfumeShop.Domain.Entities;

public sealed class Rating : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid PerfumeId { get; set; }
    public int Value { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public Perfume? Perfume { get; set; }
}
