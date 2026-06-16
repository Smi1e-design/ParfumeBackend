using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.Common.Models;
using PerfumeShop.Application.DTOs.Orders;

namespace PerfumeShop.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public sealed class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpPost("orders")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> Create(CreateOrderRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<OrderDto>.Ok(await orderService.CreateAsync(request, cancellationToken), "Order created."));

    [HttpGet("orders/history")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<OrderDto>>>> History(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<OrderDto>>.Ok(await orderService.GetHistoryAsync(cancellationToken)));

    [HttpGet("orders/{id:guid}")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> GetById(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse<OrderDto>.Ok(await orderService.GetMineByIdAsync(id, cancellationToken)));

    [Authorize(Roles = "Admin")]
    [HttpGet("admin/orders")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<OrderDto>>>> GetAll(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<OrderDto>>.Ok(await orderService.GetAllAsync(cancellationToken)));

    [Authorize(Roles = "Admin")]
    [HttpGet("admin/orders/{id:guid}")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> GetAny(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse<OrderDto>.Ok(await orderService.GetAnyByIdAsync(id, cancellationToken)));

    [Authorize(Roles = "Admin")]
    [HttpPut("admin/orders/{id:guid}/status")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> UpdateStatus(Guid id, UpdateOrderStatusRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<OrderDto>.Ok(await orderService.UpdateStatusAsync(id, request, cancellationToken), "Order status updated."));
}
