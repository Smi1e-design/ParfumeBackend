using FluentValidation;
using PerfumeShop.Application.DTOs.Cart;
using PerfumeShop.Application.DTOs.Comments;
using PerfumeShop.Application.DTOs.Orders;
using PerfumeShop.Application.DTOs.Ratings;
using PerfumeShop.Application.DTOs.Users;

namespace PerfumeShop.Application.Validators;

public sealed class CommentRequestValidator : AbstractValidator<CommentRequest>
{
    public CommentRequestValidator()
    {
        RuleFor(x => x.PerfumeId).NotEmpty();
        RuleFor(x => x.Text).NotEmpty().MaximumLength(1000);
    }
}

public sealed class RatingRequestValidator : AbstractValidator<RatingRequest>
{
    public RatingRequestValidator()
    {
        RuleFor(x => x.PerfumeId).NotEmpty();
        RuleFor(x => x.Value).InclusiveBetween(1, 5);
    }
}

public sealed class CartItemRequestValidator : AbstractValidator<CartItemRequest>
{
    public CartItemRequestValidator()
    {
        RuleFor(x => x.PerfumeId).NotEmpty();
        RuleFor(x => x.Quantity).InclusiveBetween(1, 20);
    }
}

public sealed class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(200);
    }
}

public sealed class ChangeRoleRequestValidator : AbstractValidator<ChangeRoleRequest>
{
    public ChangeRoleRequestValidator()
    {
        RuleFor(x => x.Role)
            .NotEmpty()
            .Must(role => role is "Admin" or "Client");
    }
}

public sealed class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.RecipientName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.RecipientPhone).NotEmpty().MaximumLength(30);
        RuleFor(x => x.DeliveryAddress).NotEmpty().MaximumLength(250);
        RuleFor(x => x.PaymentMethod)
            .NotEmpty()
            .Must(method => method is "Card" or "Cash on delivery");
        RuleFor(x => x.PaymentCardLabel)
            .MaximumLength(80);
        RuleFor(x => x.PaymentCardLabel)
            .NotEmpty()
            .When(x => string.Equals(x.PaymentMethod, "Card", StringComparison.OrdinalIgnoreCase));
        RuleFor(x => x.Notes).MaximumLength(500);
    }
}
