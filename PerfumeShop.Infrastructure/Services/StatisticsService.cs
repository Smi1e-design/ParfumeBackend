using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.DTOs.Admin;
using PerfumeShop.Infrastructure.Persistence;

namespace PerfumeShop.Infrastructure.Services;

public sealed class StatisticsService(
    PerfumeShopDbContext dbContext,
    IMapper mapper,
    IPerfumeService perfumeService) : IStatisticsService
{
    public async Task<DashboardStatsDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var topProducts = await GetTopProductsAsync(cancellationToken);
        var topClients = await GetTopClientsAsync(cancellationToken);
        var totalCatalogProducts = await perfumeService.CountAsync(new Application.Common.Models.PerfumeQueryParameters(), cancellationToken);
        var recentOrders = await dbContext.Orders
            .AsNoTracking()
            .Include(x => x.User)
            .OrderByDescending(x => x.CreatedAt)
            .Take(6)
            .ToListAsync(cancellationToken);
            
        return new DashboardStatsDto
        {
            TotalUsers = await dbContext.Users.CountAsync(cancellationToken),
            TotalOrders = await dbContext.Orders.CountAsync(cancellationToken),
            TotalRevenue = await dbContext.Orders.Where(x => x.Status != Domain.Enums.OrderStatus.Cancelled).SumAsync(x => (decimal?)x.TotalPrice, cancellationToken) ?? 0,
            TotalProducts = totalCatalogProducts,
            MostPopularPerfumes = topProducts.Take(5).ToList(),
            RecentOrders = mapper.Map<IReadOnlyCollection<OrderPreviewDto>>(recentOrders),
            TopClients = topClients,
            TopSellingPerfumes = topProducts.Take(8).ToList()
        };
    }

    public async Task<IReadOnlyCollection<RevenuePointDto>> GetRevenueAsync(CancellationToken cancellationToken = default)
    {
        var rows = await dbContext.Orders
            .AsNoTracking()
            .Where(x => x.Status != Domain.Enums.OrderStatus.Cancelled)
            .GroupBy(x => new { x.CreatedAt.Year, x.CreatedAt.Month })
            .OrderBy(x => x.Key.Year).ThenBy(x => x.Key.Month)
            .Select(group => new
            {
                group.Key.Year,
                group.Key.Month,
                Revenue = group.Sum(x => x.TotalPrice),
                OrdersCount = group.Count()
            })
            .ToListAsync(cancellationToken);

        return rows.Select(x => new RevenuePointDto
        {
            Label = $"{x.Year}-{x.Month:00}",
            Revenue = x.Revenue,
            OrdersCount = x.OrdersCount
        }).ToList();
    }

    public async Task<IReadOnlyCollection<TopProductDto>> GetTopProductsAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.OrderItems
            .AsNoTracking()
            .Include(x => x.Perfume)
            .GroupBy(x => new { x.PerfumeId, x.Perfume!.Name })
            .Select(group => new TopProductDto
            {
                PerfumeId = group.Key.PerfumeId,
                PerfumeName = group.Key.Name,
                SoldQuantity = group.Sum(x => x.Quantity),
                Revenue = group.Sum(x => x.Price * x.Quantity)
            })
            .OrderByDescending(x => x.SoldQuantity)
            .Take(10)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<TopClientDto>> GetTopClientsAsync(CancellationToken cancellationToken = default)
    {
        var rows = await dbContext.Orders
            .AsNoTracking()
            .Include(x => x.User)
            .GroupBy(x => new { x.UserId, x.User!.FirstName, x.User.LastName })
            .Select(group => new
            {
                UserId = group.Key.UserId,
                group.Key.FirstName,
                group.Key.LastName,
                OrdersCount = group.Count(),
                TotalSpent = group.Sum(x => x.TotalPrice)
            })
            .OrderByDescending(x => x.TotalSpent)
            .Take(10)
            .ToListAsync(cancellationToken);

        return rows.Select(x => new TopClientDto
        {
            UserId = x.UserId,
            ClientName = $"{x.FirstName} {x.LastName}",
            OrdersCount = x.OrdersCount,
            TotalSpent = x.TotalSpent
        }).ToList();
    }
}
