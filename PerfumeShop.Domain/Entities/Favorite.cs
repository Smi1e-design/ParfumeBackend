using PerfumeShop.Domain.Common;

namespace PerfumeShop.Domain.Entities;

public sealed class Favorite : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid PerfumeId { get; set; }

    public User? User { get; set; }
    public Perfume? Perfume { get; set; }
}
