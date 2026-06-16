using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.Common.Models;
using PerfumeShop.Application.DTOs.Catalog;

namespace PerfumeShop.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class CatalogController(IBrandService brandService, ICategoryService categoryService) : ControllerBase
{
    [HttpGet("brands")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<BrandDto>>>> GetBrands(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<BrandDto>>.Ok(await brandService.GetAllAsync(cancellationToken)));

    [HttpGet("brands/{id:guid}")]
    public async Task<ActionResult<ApiResponse<BrandDto>>> GetBrand(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse<BrandDto>.Ok(await brandService.GetByIdAsync(id, cancellationToken)));

    [Authorize(Roles = "Admin")]
    [HttpPost("brands")]
    public async Task<ActionResult<ApiResponse<BrandDto>>> CreateBrand(BrandRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<BrandDto>.Ok(await brandService.CreateAsync(request, cancellationToken), "Brand created."));

    [Authorize(Roles = "Admin")]
    [HttpPut("brands/{id:guid}")]
    public async Task<ActionResult<ApiResponse<BrandDto>>> UpdateBrand(Guid id, BrandRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<BrandDto>.Ok(await brandService.UpdateAsync(id, request, cancellationToken), "Brand updated."));

    [Authorize(Roles = "Admin")]
    [HttpDelete("brands/{id:guid}")]
    public async Task<IActionResult> DeleteBrand(Guid id, CancellationToken cancellationToken)
    {
        await brandService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Deleted", "Brand deleted."));
    }

    [HttpGet("categories")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<CategoryDto>>>> GetCategories(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<CategoryDto>>.Ok(await categoryService.GetAllAsync(cancellationToken)));

    [HttpGet("categories/{id:guid}")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> GetCategory(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse<CategoryDto>.Ok(await categoryService.GetByIdAsync(id, cancellationToken)));

    [Authorize(Roles = "Admin")]
    [HttpPost("categories")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> CreateCategory(CategoryRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<CategoryDto>.Ok(await categoryService.CreateAsync(request, cancellationToken), "Category created."));

    [Authorize(Roles = "Admin")]
    [HttpPut("categories/{id:guid}")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> UpdateCategory(Guid id, CategoryRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<CategoryDto>.Ok(await categoryService.UpdateAsync(id, request, cancellationToken), "Category updated."));

    [Authorize(Roles = "Admin")]
    [HttpDelete("categories/{id:guid}")]
    public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken cancellationToken)
    {
        await categoryService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Deleted", "Category deleted."));
    }
}
