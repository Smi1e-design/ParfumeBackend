using FluentValidation;
using PerfumeShop.Application.DTOs.Catalog;

namespace PerfumeShop.Application.Validators;

public sealed class PerfumeUpsertRequestValidator : AbstractValidator<PerfumeUpsertRequest>
{
    public PerfumeUpsertRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.BrandId).NotEmpty();
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.VolumeMl).GreaterThan(0);
        RuleFor(x => x.ImageUrl).NotEmpty().MaximumLength(500);
        RuleFor(x => x.TopNotes).NotEmpty();
        RuleFor(x => x.MiddleNotes).NotEmpty();
        RuleFor(x => x.BaseNotes).NotEmpty();
        RuleFor(x => x.Seasons).NotEmpty();
        RuleFor(x => x.Longevity).NotEmpty();
        RuleFor(x => x.Sillage).NotEmpty();
        RuleFor(x => x.Occasion).NotEmpty();
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
    }
}

public sealed class BrandRequestValidator : AbstractValidator<BrandRequest>
{
    public BrandRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(600);
        RuleFor(x => x.LogoUrl).NotEmpty().MaximumLength(500);
    }
}

public sealed class CategoryRequestValidator : AbstractValidator<CategoryRequest>
{
    public CategoryRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(400);
    }
}
