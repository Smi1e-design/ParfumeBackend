using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PerfumeShop.Application.Common.Exceptions;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.DTOs.Cart;
using PerfumeShop.Application.DTOs.Comments;
using PerfumeShop.Application.DTOs.Favorites;
using PerfumeShop.Application.DTOs.Orders;
using PerfumeShop.Application.DTOs.Ratings;
using PerfumeShop.Domain.Entities;
using PerfumeShop.Infrastructure.Persistence;

namespace PerfumeShop.Infrastructure.Services;

public sealed class CommentService(
    PerfumeShopDbContext dbContext,
    ICurrentUserService currentUserService,
    IMapper mapper,
    IValidator<CommentRequest> validator) : ICommentService
{
    public async Task<IReadOnlyCollection<CommentDto>> GetByPerfumeAsync(Guid perfumeId, bool includePendingForOwner, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId;
        var comments = await dbContext.Comments
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.PerfumeId == perfumeId && (x.IsApproved || (includePendingForOwner && userId.HasValue && x.UserId == userId)))
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return mapper.Map<IReadOnlyCollection<CommentDto>>(comments);
    }

    public async Task<CommentDto> CreateAsync(CommentRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var userId = currentUserService.UserId ?? throw new AppException("Unauthorized.", 401);

        var comment = new Comment
        {
            UserId = userId,
            PerfumeId = request.PerfumeId,
            Text = request.Text.Trim(),
            IsApproved = false
        };

        await dbContext.Comments.AddAsync(comment, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return (await GetByPerfumeAsync(request.PerfumeId, true, cancellationToken)).First(x => x.Id == comment.Id);
    }

    public async Task<CommentDto> UpdateAsync(Guid id, CommentRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var userId = currentUserService.UserId ?? throw new AppException("Unauthorized.", 401);

        var comment = await dbContext.Comments
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Comment not found !", 404);

        if (comment.UserId != userId)
        {
            throw new AppException("You can edit only your own comments !", 403);
        }

        comment.Text = request.Text.Trim();
        comment.IsApproved = false;
        await dbContext.SaveChangesAsync(cancellationToken);
        return mapper.Map<CommentDto>(comment);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId ?? throw new AppException("Unauthorized.", 401);
        var isAdmin = currentUserService.Role == "Admin";

        var comment = await dbContext.Comments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Comment not found.", 404);

        if (!isAdmin && comment.UserId != userId)
        {
            throw new AppException("You can delete only your own comments.", 403);
        }

        dbContext.Comments.Remove(comment);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<CommentDto>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        var comments = await dbContext.Comments
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => !x.IsApproved)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return mapper.Map<IReadOnlyCollection<CommentDto>>(comments);
    }

    public async Task ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var comment = await dbContext.Comments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Comment not found.", 404);
        comment.IsApproved = true;
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

public sealed class RatingService(
    PerfumeShopDbContext dbContext,
    ICurrentUserService currentUserService,
    IValidator<RatingRequest> validator) : IRatingService
{
    public async Task<RatingSummaryDto> CreateOrUpdateAsync(RatingRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var userId = currentUserService.UserId ?? throw new AppException("Unauthorized.", 401);

        var rating = await dbContext.Ratings.FirstOrDefaultAsync(
            x => x.PerfumeId == request.PerfumeId && x.UserId == userId,
            cancellationToken);

        if (rating is null)
        {
            rating = new Rating { PerfumeId = request.PerfumeId, UserId = userId, Value = request.Value };
            await dbContext.Ratings.AddAsync(rating, cancellationToken);
        }
        else
        {
            rating.Value = request.Value;
            rating.CreatedAt = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return await GetByPerfumeAsync(request.PerfumeId, cancellationToken);
    }

    public async Task<RatingSummaryDto> GetByPerfumeAsync(Guid perfumeId, CancellationToken cancellationToken = default)
    {
        var ratings = await dbContext.Ratings.AsNoTracking().Where(x => x.PerfumeId == perfumeId).ToListAsync(cancellationToken);
        return new RatingSummaryDto
        {
            PerfumeId = perfumeId,
            AverageRating = ratings.Count == 0 ? 0 : Math.Round(ratings.Average(x => x.Value), 1),
            TotalRatings = ratings.Count
        };
    }
}

public sealed class FavoriteService(
    PerfumeShopDbContext dbContext,
    ICurrentUserService currentUserService) : IFavoriteService
{
    public async Task<IReadOnlyCollection<FavoriteDto>> GetMineAsync(CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId ?? throw new AppException("Unauthorized.", 401);
        var favorites = await dbContext.Favorites
            .AsNoTracking()
            .Include(x => x.Perfume)
            .ThenInclude(perfume => perfume!.Brand)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
        var slugMap = ServiceHelpers.BuildPerfumeSlugMap(await dbContext.Perfumes
            .AsNoTracking()
            .Select(x => new Perfume
            {
                Id = x.Id,
                Name = x.Name,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken));

        return favorites.Select(favorite => new FavoriteDto
        {
            Id = favorite.Id,
            PerfumeId = favorite.PerfumeId,
            Slug = slugMap[favorite.PerfumeId],
            PerfumeName = favorite.Perfume!.Name,
            BrandName = favorite.Perfume.Brand!.Name,
            Price = favorite.Perfume.Price,
            ImageUrl = favorite.Perfume.ImageUrl,
            ThumbnailUrl = favorite.Perfume.ThumbnailUrl,
            VerifiedImageUrl = favorite.Perfume.VerifiedImageUrl,
            BrandLogoUrl = favorite.Perfume.Brand.LogoUrl
        }).ToList();
    }

    public async Task ToggleAsync(Guid perfumeId, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId ?? throw new AppException("Unauthorized.", 401);
        var favorite = await dbContext.Favorites.FirstOrDefaultAsync(
            x => x.UserId == userId && x.PerfumeId == perfumeId,
            cancellationToken);

        if (favorite is null)
        {
            await dbContext.Favorites.AddAsync(new Favorite { UserId = userId, PerfumeId = perfumeId }, cancellationToken);
        }
        else
        {
            dbContext.Favorites.Remove(favorite);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(Guid perfumeId, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId ?? throw new AppException("Unauthorized.", 401);
        var favorite = await dbContext.Favorites.FirstOrDefaultAsync(
            x => x.UserId == userId && x.PerfumeId == perfumeId,
            cancellationToken);

        if (favorite is null)
        {
            return;
        }

        dbContext.Favorites.Remove(favorite);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

public sealed class CartService(
    PerfumeShopDbContext dbContext,
    ICurrentUserService currentUserService,
    IValidator<CartItemRequest> validator) : ICartService
{
    public async Task<CartDto> GetMineAsync(CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(cancellationToken);
        await dbContext.Entry(cart).Collection(x => x.Items).Query()
            .Include(x => x.Perfume)!.ThenInclude(perfume => perfume!.Brand)
            .LoadAsync(cancellationToken);
        return ToCartDto(cart);
    }

    public async Task<CartDto> AddItemAsync(CartItemRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var cart = await GetOrCreateCartAsync(cancellationToken);
        var perfume = await dbContext.Perfumes.FirstOrDefaultAsync(x => x.Id == request.PerfumeId, cancellationToken)
            ?? throw new AppException("Perfume not found.", 404);

        var item = await dbContext.CartItems.Include(x => x.Perfume)
            .FirstOrDefaultAsync(x => x.CartId == cart.Id && x.PerfumeId == request.PerfumeId, cancellationToken);

        var quantity = (item?.Quantity ?? 0) + request.Quantity;
        if (quantity > perfume.StockQuantity)
        {
            throw new AppException("Requested quantity exceeds stock.");
        }

        if (item is null)
        {
            await dbContext.CartItems.AddAsync(new CartItem
            {
                CartId = cart.Id,
                PerfumeId = request.PerfumeId,
                Quantity = request.Quantity
            }, cancellationToken);
        }
        else
        {
            item.Quantity = quantity;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return await GetMineAsync(cancellationToken);
    }

    public async Task<CartDto> UpdateItemAsync(Guid itemId, CartItemRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var cart = await GetOrCreateCartAsync(cancellationToken);
        var item = await dbContext.CartItems.Include(x => x.Perfume)
            .FirstOrDefaultAsync(x => x.Id == itemId && x.CartId == cart.Id, cancellationToken)
            ?? throw new AppException("Cart item not found.", 404);

        if (request.Quantity > item.Perfume!.StockQuantity)
        {
            throw new AppException("Requested quantity exceeds stock.");
        }

        item.Quantity = request.Quantity;
        await dbContext.SaveChangesAsync(cancellationToken);
        return await GetMineAsync(cancellationToken);
    }

    public async Task RemoveItemAsync(Guid itemId, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(cancellationToken);
        var item = await dbContext.CartItems.FirstOrDefaultAsync(x => x.Id == itemId && x.CartId == cart.Id, cancellationToken)
            ?? throw new AppException("Cart item not found.", 404);

        dbContext.CartItems.Remove(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(cancellationToken);
        var items = await dbContext.CartItems.Where(x => x.CartId == cart.Id).ToListAsync(cancellationToken);
        dbContext.CartItems.RemoveRange(items);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<Cart> GetOrCreateCartAsync(CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new AppException("Unauthorized.", 401);
        var cart = await dbContext.Carts.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
        if (cart is not null)
        {
            return cart;
        }

        cart = new Cart { UserId = userId };
        await dbContext.Carts.AddAsync(cart, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return cart;
    }

    private CartDto ToCartDto(Cart cart)
    {
        var slugMap = ServiceHelpers.BuildPerfumeSlugMap(cart.Items
            .Where(x => x.Perfume is not null)
            .Select(x => x.Perfume!)
            .DistinctBy(x => x.Id)
            .ToList());
        var items = cart.Items.Select(item => new CartItemDto
        {
            Id = item.Id,
            PerfumeId = item.PerfumeId,
            Slug = slugMap[item.PerfumeId],
            PerfumeName = item.Perfume!.Name,
            ImageUrl = item.Perfume.ImageUrl,
            ThumbnailUrl = item.Perfume.ThumbnailUrl,
            VerifiedImageUrl = item.Perfume.VerifiedImageUrl,
            BrandLogoUrl = item.Perfume.Brand?.LogoUrl ?? string.Empty,
            UnitPrice = item.Perfume.Price,
            Quantity = item.Quantity,
            TotalPrice = item.Perfume.Price * item.Quantity
        }).ToList();

        return new CartDto
        {
            Id = cart.Id,
            UserId = cart.UserId,
            Items = items,
            TotalPrice = items.Sum(x => x.TotalPrice)
        };
    }
}

public sealed class OrderService(
    PerfumeShopDbContext dbContext,
    ICurrentUserService currentUserService,
    IValidator<CreateOrderRequest> validator) : IOrderService
{
    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var userId = currentUserService.UserId ?? throw new AppException("Unauthorized.", 401);

        var cart = await dbContext.Carts
            .Include(x => x.Items)!.ThenInclude(x => x.Perfume)
            .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken)
            ?? throw new AppException("Cart not found.", 404);

        if (cart.Items.Count == 0)
        {
            throw new AppException("Cart is empty.");
        }

        foreach (var item in cart.Items)
        {
            if (item.Quantity > item.Perfume!.StockQuantity)
            {
                throw new AppException($"Insufficient stock for {item.Perfume.Name}.");
            }
        }

        var order = new Order
        {
            UserId = userId,
            TotalPrice = cart.Items.Sum(x => x.Perfume!.Price * x.Quantity),
            RecipientName = request.RecipientName.Trim(),
            RecipientPhone = request.RecipientPhone.Trim(),
            DeliveryAddress = request.DeliveryAddress.Trim(),
            PaymentMethod = request.PaymentMethod.Trim(),
            PaymentCardLabel = string.Equals(request.PaymentMethod, "Card", StringComparison.OrdinalIgnoreCase)
                ? request.PaymentCardLabel.Trim()
                : string.Empty,
            Notes = request.Notes?.Trim() ?? string.Empty,
            Items = cart.Items.Select(item =>
            {
                item.Perfume!.StockQuantity -= item.Quantity;
                return new OrderItem
                {
                    PerfumeId = item.PerfumeId,
                    Quantity = item.Quantity,
                    Price = item.Perfume.Price
                };
            }).ToList()
        };

        await dbContext.Orders.AddAsync(order, cancellationToken);
        dbContext.CartItems.RemoveRange(cart.Items);
        await dbContext.SaveChangesAsync(cancellationToken);

        return await GetMineByIdAsync(order.Id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<OrderDto>> GetHistoryAsync(CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId ?? throw new AppException("Unauthorized.", 401);
        var orders = await QueryOrders().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        return MapOrders(orders);
    }

    public async Task<OrderDto> GetMineByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId ?? throw new AppException("Unauthorized.", 401);
        var order = await QueryOrders().FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken)
            ?? throw new AppException("Order not found.", 404);
        return MapOrder(order);
    }

    public async Task<IReadOnlyCollection<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await QueryOrders().ToListAsync(cancellationToken);
        return MapOrders(orders);
    }

    public async Task<OrderDto> GetAnyByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await QueryOrders().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Order not found.", 404);
        return MapOrder(order);
    }

    public async Task<OrderDto> UpdateStatusAsync(Guid id, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default)
    {
        var order = await dbContext.Orders.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("Order not found.", 404);
        order.Status = request.Status;
        await dbContext.SaveChangesAsync(cancellationToken);
        return await GetAnyByIdAsync(id, cancellationToken);
    }

    private IQueryable<Order> QueryOrders() =>
        dbContext.Orders
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Items)!.ThenInclude(x => x.Perfume)
            .OrderByDescending(x => x.CreatedAt);

    private IReadOnlyCollection<OrderDto> MapOrders(IReadOnlyCollection<Order> orders)
    {
        var perfumes = orders
            .SelectMany(order => order.Items)
            .Where(item => item.Perfume is not null)
            .Select(item => item.Perfume!)
            .DistinctBy(perfume => perfume.Id)
            .ToList();

        var slugMap = ServiceHelpers.BuildPerfumeSlugMap(perfumes);
        return orders.Select(order => MapOrder(order, slugMap)).ToList();
    }

    private OrderDto MapOrder(Order order)
    {
        var perfumes = order.Items
            .Where(item => item.Perfume is not null)
            .Select(item => item.Perfume!)
            .DistinctBy(perfume => perfume.Id)
            .ToList();

        var slugMap = ServiceHelpers.BuildPerfumeSlugMap(perfumes);
        return MapOrder(order, slugMap);
    }

    private static OrderDto MapOrder(Order order, IReadOnlyDictionary<Guid, string> slugMap) =>
        new()
        {
            Id = order.Id,
            UserId = order.UserId,
            UserName = $"{order.User!.FirstName} {order.User.LastName}",
            TotalPrice = order.TotalPrice,
            Status = order.Status,
            RecipientName = order.RecipientName,
            RecipientPhone = order.RecipientPhone,
            DeliveryAddress = order.DeliveryAddress,
            PaymentMethod = order.PaymentMethod,
            PaymentCardLabel = order.PaymentCardLabel,
            Notes = order.Notes,
            CreatedAt = order.CreatedAt,
            Items = order.Items.Select(item => new OrderItemDto
            {
                Id = item.Id,
                PerfumeId = item.PerfumeId,
                Slug = slugMap[item.PerfumeId],
                PerfumeName = item.Perfume!.Name,
                Quantity = item.Quantity,
                Price = item.Price
            }).ToList()
        };
}
