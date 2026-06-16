using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.Common.Models;
using PerfumeShop.Application.DTOs.Cart;

namespace PerfumeShop.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/cart")]
public sealed class CartController(ICartService cartService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<CartDto>>> Get(CancellationToken cancellationToken) =>
        Ok(ApiResponse<CartDto>.Ok(await cartService.GetMineAsync(cancellationToken)));

    [HttpPost("items")]
    public async Task<ActionResult<ApiResponse<CartDto>>> AddItem(CartItemRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<CartDto>.Ok(await cartService.AddItemAsync(request, cancellationToken), "Item added to cart."));

    [HttpPut("items/{id:guid}")]
    public async Task<ActionResult<ApiResponse<CartDto>>> UpdateItem(Guid id, CartItemRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<CartDto>.Ok(await cartService.UpdateItemAsync(id, request, cancellationToken), "Cart updated."));

    [HttpDelete("items/{id:guid}")]
    public async Task<IActionResult> DeleteItem(Guid id, CancellationToken cancellationToken)
    {
        await cartService.RemoveItemAsync(id, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Deleted", "Item removed from cart."));
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> Clear(CancellationToken cancellationToken)
    {
        await cartService.ClearAsync(cancellationToken);
        return Ok(ApiResponse<string>.Ok("Cleared", "Cart cleared."));
    }
}
