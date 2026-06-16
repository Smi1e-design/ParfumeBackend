using PerfumeShop.Domain.Common;

namespace PerfumeShop.Domain.Entities;

public sealed class OrderItem : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid PerfumeId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    public Order? Order { get; set; }
    public Perfume? Perfume { get; set; }
}
