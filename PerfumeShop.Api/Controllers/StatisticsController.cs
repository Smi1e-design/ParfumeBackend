using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.Common.Models;
using PerfumeShop.Application.DTOs.Admin;

namespace PerfumeShop.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/statistics")]
public sealed class StatisticsController(IStatisticsService statisticsService) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> Dashboard(CancellationToken cancellationToken) =>
        Ok(ApiResponse<DashboardStatsDto>.Ok(await statisticsService.GetDashboardAsync(cancellationToken)));

    [HttpGet("revenue")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<RevenuePointDto>>>> Revenue(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<RevenuePointDto>>.Ok(await statisticsService.GetRevenueAsync(cancellationToken)));

    [HttpGet("top-products")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<TopProductDto>>>> TopProducts(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<TopProductDto>>.Ok(await statisticsService.GetTopProductsAsync(cancellationToken)));

    [HttpGet("top-clients")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<TopClientDto>>>> TopClients(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<TopClientDto>>.Ok(await statisticsService.GetTopClientsAsync(cancellationToken)));
}
