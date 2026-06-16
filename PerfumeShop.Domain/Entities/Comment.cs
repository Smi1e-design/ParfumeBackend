using PerfumeShop.Domain.Common;

namespace PerfumeShop.Domain.Entities;

public sealed class Comment : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid PerfumeId { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsApproved { get; set; }

    public User? User { get; set; }
    public Perfume? Perfume { get; set; }
}
