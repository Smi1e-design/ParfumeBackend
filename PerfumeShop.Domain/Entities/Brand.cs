using PerfumeShop.Domain.Common;

namespace PerfumeShop.Domain.Entities;

public sealed class Brand : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public ICollection<Perfume> Perfumes { get; set; } = new List<Perfume>();
}
