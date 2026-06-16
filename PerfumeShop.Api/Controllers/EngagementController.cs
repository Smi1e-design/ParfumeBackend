using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.Common.Models;
using PerfumeShop.Application.DTOs.Favorites;
using PerfumeShop.Application.DTOs.Ratings;

namespace PerfumeShop.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class EngagementController(IRatingService ratingService, IFavoriteService favoriteService) : ControllerBase
{
    [Authorize]
    [HttpPost("ratings")]
    public async Task<ActionResult<ApiResponse<RatingSummaryDto>>> Rate(RatingRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<RatingSummaryDto>.Ok(await ratingService.CreateOrUpdateAsync(request, cancellationToken), "Rating saved."));

    [HttpGet("ratings/perfume/{id:guid}")]
    public async Task<ActionResult<ApiResponse<RatingSummaryDto>>> GetRating(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse<RatingSummaryDto>.Ok(await ratingService.GetByPerfumeAsync(id, cancellationToken)));

    [Authorize]
    [HttpGet("favorites")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<FavoriteDto>>>> GetFavorites(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<FavoriteDto>>.Ok(await favoriteService.GetMineAsync(cancellationToken)));

    [Authorize]
    [HttpPost("favorites/{perfumeId:guid}")]
    public async Task<IActionResult> ToggleFavorite(Guid perfumeId, CancellationToken cancellationToken)
    {
        await favoriteService.ToggleAsync(perfumeId, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Toggled", "Favorite updated."));
    }

    [Authorize]
    [HttpDelete("favorites/{perfumeId:guid}")]
    public async Task<IActionResult> RemoveFavorite(Guid perfumeId, CancellationToken cancellationToken)
    {
        await favoriteService.RemoveAsync(perfumeId, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Removed", "Favorite updated."));
    }
}
