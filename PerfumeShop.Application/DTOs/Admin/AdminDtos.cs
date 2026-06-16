namespace PerfumeShop.Application.DTOs.Admin;

public sealed class DashboardStatsDto
{
    public int TotalUsers { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalProducts { get; set; }
    public IReadOnlyCollection<TopProductDto> MostPopularPerfumes { get; set; } = Array.Empty<TopProductDto>();
    public IReadOnlyCollection<OrderPreviewDto> RecentOrders { get; set; } = Array.Empty<OrderPreviewDto>();
    public IReadOnlyCollection<TopClientDto> TopClients { get; set; } = Array.Empty<TopClientDto>();
    public IReadOnlyCollection<TopProductDto> TopSellingPerfumes { get; set; } = Array.Empty<TopProductDto>();
}

public sealed class RevenuePointDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int OrdersCount { get; set; }
}

public sealed class TopProductDto
{
    public Guid PerfumeId { get; set; }
    public string PerfumeName { get; set; } = string.Empty;
    public int SoldQuantity { get; set; }
    public decimal Revenue { get; set; }
}

public sealed class TopClientDto
{
    public Guid UserId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int OrdersCount { get; set; }
    public decimal TotalSpent { get; set; }
}

public sealed class OrderPreviewDto
{
    public Guid OrderId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
