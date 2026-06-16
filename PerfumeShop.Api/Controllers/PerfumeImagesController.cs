using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.Common.Models;
using PerfumeShop.Application.DTOs.Catalog;

namespace PerfumeShop.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/perfume-images")]
public sealed class PerfumeImagesController(IPerfumeImageService perfumeImageService) : ControllerBase
{
    [HttpPost("resolve/{perfumeId:guid}")]
    public async Task<ActionResult<ApiResponse<PerfumeImageCacheDto>>> Resolve(Guid perfumeId, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PerfumeImageCacheDto>.Ok(await perfumeImageService.ResolveAsync(perfumeId, cancellationToken)));

    [HttpPost("resolve-all")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<PerfumeImageCacheDto>>>> ResolveAll(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<PerfumeImageCacheDto>>.Ok(await perfumeImageService.ResolveAllAsync(cancellationToken)));
}
