using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PerfumeShop.Application.Common.Exceptions;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.Common.Models;
using PerfumeShop.Application.DTOs.Catalog;
using PerfumeShop.Domain.Entities;
using PerfumeShop.Domain.Enums;
using PerfumeShop.Infrastructure.Persistence;

namespace PerfumeShop.Infrastructure.Services;

public sealed class PerfumeService(
    PerfumeShopDbContext dbContext,
    ICurrentUserService currentUserService,
    IPerfumeImageService perfumeImageService,
    IValidator<PerfumeUpsertRequest> validator) : IPerfumeService
{
    public async Task<PagedResult<PerfumeCardDto>> GetPagedAsync(PerfumeQueryParameters query, CancellationToken cancellationToken = default)
    {
        var source = BuildCatalogQuery(query, applySorting: true);

        var totalCount = await source.CountAsync(cancellationToken);
        var items = await source
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);
        var slugMap = await GetSlugMapAsync(cancellationToken);
        var imageMap = await perfumeImageService.EnsureResolvedForPerfumesAsync(items.Select(x => x.Id).ToList(), cancellationToken);

        return new PagedResult<PerfumeCardDto>
        {
            Items = items.Select(x =>
            {
                if (imageMap.TryGetValue(x.Id, out var image))
                {
                    x.ImageUrl = image.ImageUrl;
                    x.ThumbnailUrl = image.ThumbnailUrl;
                    x.VerifiedImageUrl = image.VerifiedImageUrl;
                }

                return ServiceHelpers.ToCardDto(x, currentUserService.UserId, slugMap[x.Id]);
            }).ToList(),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public Task<int> CountAsync(PerfumeQueryParameters query, CancellationToken cancellationToken = default) =>
        BuildCatalogQuery(query, applySorting: false).CountAsync(cancellationToken);

    public async Task<PerfumeDetailsDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var perfume = await dbContext.Perfumes
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Brand)
            .Include(x => x.Category)
            .Include(x => x.Ratings)
            .Include(x => x.Favorites)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Perfume not found.", 404);
        var slugMap = await GetSlugMapAsync(cancellationToken);
        var imageMap = await perfumeImageService.EnsureResolvedForPerfumesAsync([perfume.Id], cancellationToken);

        if (imageMap.TryGetValue(perfume.Id, out var image))
        {
            perfume.ImageUrl = image.ImageUrl;
            perfume.ThumbnailUrl = image.ThumbnailUrl;
            perfume.VerifiedImageUrl = image.VerifiedImageUrl;
        }

        return ServiceHelpers.ToDetailsDto(perfume, currentUserService.UserId, slugMap[perfume.Id]);
    }

    public async Task<PerfumeDetailsDto> GetBySlugAsync(string slugOrId, CancellationToken cancellationToken = default)
    {
        if (Guid.TryParse(slugOrId, out var id))
        {
            return await GetByIdAsync(id, cancellationToken);
        }

        var slugMap = await GetSlugMapAsync(cancellationToken);
        var matchedPerfumeId = slugMap.FirstOrDefault(x => string.Equals(x.Value, slugOrId.Trim().Trim('/'), StringComparison.OrdinalIgnoreCase)).Key;

        if (matchedPerfumeId == Guid.Empty)
        {
            throw new AppException("Perfume not found.", 404);
        }

        return await GetByIdAsync(matchedPerfumeId, cancellationToken);
    }

    public async Task<PerfumeDetailsDto> CreateAsync(PerfumeUpsertRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        await EnsureCatalogReferencesAsync(request.BrandId, request.CategoryId, cancellationToken);

        var perfume = new Perfume();
        Apply(perfume, request);
        await dbContext.Perfumes.AddAsync(perfume, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await perfumeImageService.ResolveAsync(perfume.Id, cancellationToken);
        return await GetByIdAsync(perfume.Id, cancellationToken);
    }

    public async Task<PerfumeDetailsDto> UpdateAsync(Guid id, PerfumeUpsertRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        await EnsureCatalogReferencesAsync(request.BrandId, request.CategoryId, cancellationToken);

        var perfume = await dbContext.Perfumes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Perfume not found.", 404);

        Apply(perfume, request);
        await dbContext.SaveChangesAsync(cancellationToken);
        await perfumeImageService.ResolveAsync(id, cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var perfume = await dbContext.Perfumes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Perfume not found.", 404);

        dbContext.Perfumes.Remove(perfume);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<PerfumeCardDto>> GetFeaturedAsync(CancellationToken cancellationToken = default)
    {
        var perfumes = await dbContext.Perfumes
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Brand)
            .Include(x => x.Category)
            .Include(x => x.Ratings)
            .Include(x => x.Favorites)
            .OrderByDescending(x => x.Ratings.Any() ? x.Ratings.Average(r => r.Value) : 0)
            .ThenByDescending(x => x.CreatedAt)
            .Take(8)
            .ToListAsync(cancellationToken);
        var slugMap = await GetSlugMapAsync(cancellationToken);
        var imageMap = await perfumeImageService.EnsureResolvedForPerfumesAsync(perfumes.Select(x => x.Id).ToList(), cancellationToken);

        return perfumes.Select(x =>
        {
            if (imageMap.TryGetValue(x.Id, out var image))
            {
                x.ImageUrl = image.ImageUrl;
                x.ThumbnailUrl = image.ThumbnailUrl;
                x.VerifiedImageUrl = image.VerifiedImageUrl;
            }

            return ServiceHelpers.ToCardDto(x, currentUserService.UserId, slugMap[x.Id]);
        }).ToList();
    }

    private IQueryable<Perfume> BuildCatalogQuery(PerfumeQueryParameters query, bool applySorting)
    {
        var source = dbContext.Perfumes
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Brand)
            .Include(x => x.Category)
            .Include(x => x.Ratings)
            .Include(x => x.Favorites)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            source = source.Where(x => x.Name.ToLower().Contains(query.Search.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(query.Brand))
        {
            source = source.Where(x => x.Brand!.Name.ToLower() == query.Brand.ToLower());
        }

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            source = source.Where(x => x.Category!.Name.ToLower() == query.Category.ToLower());
        }

        if (!string.IsNullOrWhiteSpace(query.Gender) && Enum.TryParse<GenderType>(query.Gender, true, out var gender))
        {
            source = source.Where(x => x.Gender == gender);
        }

        if (!string.IsNullOrWhiteSpace(query.Season))
        {
            source = source.Where(x => x.Seasons.ToLower().Contains(query.Season.ToLower()));
        }

        if (query.MinPrice.HasValue)
        {
            source = source.Where(x => x.Price >= query.MinPrice.Value);
        }

        if (query.MaxPrice.HasValue)
        {
            source = source.Where(x => x.Price <= query.MaxPrice.Value);
        }

        if (!applySorting)
        {
            return source;
        }

        return query.SortBy?.ToLowerInvariant() switch
        {
            "price_desc" => source.OrderByDescending(x => x.Price),
            "price_asc" => source.OrderBy(x => x.Price),
            "name_asc" => source.OrderBy(x => x.Name),
            "name_desc" => source.OrderByDescending(x => x.Name),
            "newest" => source.OrderByDescending(x => x.CreatedAt),
            _ => source.OrderByDescending(x => x.Ratings.Any() ? x.Ratings.Average(r => r.Value) : 0)
        };
    }

    private async Task<IReadOnlyDictionary<Guid, string>> GetSlugMapAsync(CancellationToken cancellationToken)
    {
        var perfumes = await dbContext.Perfumes
            .AsNoTracking()
            .Select(x => new ServiceHelpers.PerfumeSlugSource(x.Id, x.Name, x.Brand!.Name, x.CreatedAt))
            .ToListAsync(cancellationToken);

        return ServiceHelpers.BuildPerfumeSlugMap(perfumes);
    }

    private async Task EnsureCatalogReferencesAsync(Guid brandId, Guid categoryId, CancellationToken cancellationToken)
    {
        var brandExists = await dbContext.Brands.AnyAsync(x => x.Id == brandId, cancellationToken);
        var categoryExists = await dbContext.Categories.AnyAsync(x => x.Id == categoryId, cancellationToken);
        if (!brandExists || !categoryExists)
        {
            throw new AppException("Brand or category does not exist.");
        }
    }

    private static void Apply(Perfume perfume, PerfumeUpsertRequest request)
    {
        perfume.Name = request.Name.Trim();
        perfume.BrandId = request.BrandId;
        perfume.CategoryId = request.CategoryId;
        perfume.Description = request.Description.Trim();
        perfume.Price = request.Price;
        perfume.VolumeMl = request.VolumeMl;
        perfume.Gender = request.Gender;
        perfume.ImageUrl = request.ImageUrl.Trim();
        perfume.TopNotes = ServiceHelpers.JoinCsv(request.TopNotes);
        perfume.MiddleNotes = ServiceHelpers.JoinCsv(request.MiddleNotes);
        perfume.BaseNotes = ServiceHelpers.JoinCsv(request.BaseNotes);
        perfume.Seasons = ServiceHelpers.JoinCsv(request.Seasons);
        perfume.Longevity = request.Longevity.Trim();
        perfume.Sillage = request.Sillage.Trim();
        perfume.Occasion = request.Occasion.Trim();
        perfume.StockQuantity = request.StockQuantity;
    }
}

public sealed class BrandService(
    PerfumeShopDbContext dbContext,
    IMapper mapper,
    IValidator<BrandRequest> validator) : IBrandService
{
    public async Task<IReadOnlyCollection<BrandDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        mapper.Map<IReadOnlyCollection<BrandDto>>(await dbContext.Brands.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken));

    public async Task<BrandDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var brand = await dbContext.Brands.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Brand not found.", 404);
        return mapper.Map<BrandDto>(brand);
    }

    public async Task<BrandDto> CreateAsync(BrandRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var brand = new Brand
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            LogoUrl = request.LogoUrl.Trim()
        };

        await dbContext.Brands.AddAsync(brand, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return mapper.Map<BrandDto>(brand);
    }

    public async Task<BrandDto> UpdateAsync(Guid id, BrandRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var brand = await dbContext.Brands.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Brand not found.", 404);

        brand.Name = request.Name.Trim();
        brand.Description = request.Description.Trim();
        brand.LogoUrl = request.LogoUrl.Trim();
        await dbContext.SaveChangesAsync(cancellationToken);
        return mapper.Map<BrandDto>(brand);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var brand = await dbContext.Brands.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Brand not found.", 404);
        dbContext.Brands.Remove(brand);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

public sealed class CategoryService(
    PerfumeShopDbContext dbContext,
    IMapper mapper,
    IValidator<CategoryRequest> validator) : ICategoryService
{
    public async Task<IReadOnlyCollection<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        mapper.Map<IReadOnlyCollection<CategoryDto>>(await dbContext.Categories.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken));

    public async Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await dbContext.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Category not found.", 404);
        return mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> CreateAsync(CategoryRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var category = new Category
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim()
        };

        await dbContext.Categories.AddAsync(category, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, CategoryRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var category = await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Category not found.", 404);

        category.Name = request.Name.Trim();
        category.Description = request.Description.Trim();
        await dbContext.SaveChangesAsync(cancellationToken);
        return mapper.Map<CategoryDto>(category);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Category not found.", 404);
        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
