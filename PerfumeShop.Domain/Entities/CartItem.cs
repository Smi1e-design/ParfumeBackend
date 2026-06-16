using PerfumeShop.Domain.Common;

namespace PerfumeShop.Domain.Entities;

public sealed class CartItem : BaseEntity
{
    public Guid CartId { get; set; }
    public Guid PerfumeId { get; set; }
    public int Quantity { get; set; }

    public Cart? Cart { get; set; }
    public Perfume? Perfume { get; set; }
}
