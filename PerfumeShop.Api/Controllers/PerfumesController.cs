using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.Common.Models;
using PerfumeShop.Application.DTOs.Catalog;

namespace PerfumeShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PerfumesController(IPerfumeService perfumeService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<PerfumeCardDto>>>> GetPaged([FromQuery] PerfumeQueryParameters query, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<PerfumeCardDto>>.Ok(await perfumeService.GetPagedAsync(query, cancellationToken)));

    [HttpGet("featured")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<PerfumeCardDto>>>> GetFeatured(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<PerfumeCardDto>>.Ok(await perfumeService.GetFeaturedAsync(cancellationToken)));

    [HttpGet("{slugOrId}")]
    public async Task<ActionResult<ApiResponse<PerfumeDetailsDto>>> GetById(string slugOrId, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PerfumeDetailsDto>.Ok(await perfumeService.GetBySlugAsync(slugOrId, cancellationToken)));

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<PerfumeDetailsDto>>> Create(PerfumeUpsertRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PerfumeDetailsDto>.Ok(await perfumeService.CreateAsync(request, cancellationToken), "Perfume created."));

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<PerfumeDetailsDto>>> Update(Guid id, PerfumeUpsertRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PerfumeDetailsDto>.Ok(await perfumeService.UpdateAsync(id, request, cancellationToken), "Perfume updated."));

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await perfumeService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Deleted", "Perfume deleted."));
    }
}
