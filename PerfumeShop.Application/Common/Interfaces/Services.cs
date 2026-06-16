using PerfumeShop.Application.Common.Models;
using PerfumeShop.Application.DTOs.Admin;
using PerfumeShop.Application.DTOs.Auth;
using PerfumeShop.Application.DTOs.Cart;
using PerfumeShop.Application.DTOs.Catalog;
using PerfumeShop.Application.DTOs.Comments;
using PerfumeShop.Application.DTOs.Favorites;
using PerfumeShop.Application.DTOs.Orders;
using PerfumeShop.Application.DTOs.Ratings;
using PerfumeShop.Application.DTOs.Users;

namespace PerfumeShop.Application.Common.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
    Task LogoutAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
}

public interface IUserService
{
    Task<IReadOnlyCollection<UserDto>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<UserProfileDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserProfileDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default);
    Task<UserProfileDto> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default);
    Task<UserProfileDto> SetRoleAsync(Guid id, ChangeRoleRequest request, CancellationToken cancellationToken = default);
    Task SetBlockStateAsync(Guid id, bool isBlocked, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IPerfumeService
{
    Task<PagedResult<PerfumeCardDto>> GetPagedAsync(PerfumeQueryParameters query, CancellationToken cancellationToken = default);
    Task<int> CountAsync(PerfumeQueryParameters query, CancellationToken cancellationToken = default);
    Task<PerfumeDetailsDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PerfumeDetailsDto> GetBySlugAsync(string slugOrId, CancellationToken cancellationToken = default);
    Task<PerfumeDetailsDto> CreateAsync(PerfumeUpsertRequest request, CancellationToken cancellationToken = default);
    Task<PerfumeDetailsDto> UpdateAsync(Guid id, PerfumeUpsertRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PerfumeCardDto>> GetFeaturedAsync(CancellationToken cancellationToken = default);
}

public interface IPerfumeImageService
{
    Task<PerfumeImageCacheDto> ResolveAsync(Guid perfumeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PerfumeImageCacheDto>> ResolveAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<Guid, PerfumeImageCacheDto>> EnsureResolvedForPerfumesAsync(IReadOnlyCollection<Guid> perfumeIds, CancellationToken cancellationToken = default);
}

public interface IBrandService
{
    Task<IReadOnlyCollection<BrandDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<BrandDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BrandDto> CreateAsync(BrandRequest request, CancellationToken cancellationToken = default);
    Task<BrandDto> UpdateAsync(Guid id, BrandRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface ICategoryService
{
    Task<IReadOnlyCollection<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CategoryDto> CreateAsync(CategoryRequest request, CancellationToken cancellationToken = default);
    Task<CategoryDto> UpdateAsync(Guid id, CategoryRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface ICommentService
{
    Task<IReadOnlyCollection<CommentDto>> GetByPerfumeAsync(Guid perfumeId, bool includePendingForOwner, CancellationToken cancellationToken = default);
    Task<CommentDto> CreateAsync(CommentRequest request, CancellationToken cancellationToken = default);
    Task<CommentDto> UpdateAsync(Guid id, CommentRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CommentDto>> GetPendingAsync(CancellationToken cancellationToken = default);
    Task ApproveAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IRatingService
{
    Task<RatingSummaryDto> CreateOrUpdateAsync(RatingRequest request, CancellationToken cancellationToken = default);
    Task<RatingSummaryDto> GetByPerfumeAsync(Guid perfumeId, CancellationToken cancellationToken = default);
}

public interface IFavoriteService
{
    Task<IReadOnlyCollection<FavoriteDto>> GetMineAsync(CancellationToken cancellationToken = default);
    Task ToggleAsync(Guid perfumeId, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid perfumeId, CancellationToken cancellationToken = default);
}

public interface ICartService
{
    Task<CartDto> GetMineAsync(CancellationToken cancellationToken = default);
    Task<CartDto> AddItemAsync(CartItemRequest request, CancellationToken cancellationToken = default);
    Task<CartDto> UpdateItemAsync(Guid itemId, CartItemRequest request, CancellationToken cancellationToken = default);
    Task RemoveItemAsync(Guid itemId, CancellationToken cancellationToken = default);
    Task ClearAsync(CancellationToken cancellationToken = default);
}

public interface IOrderService
{
    Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<OrderDto>> GetHistoryAsync(CancellationToken cancellationToken = default);
    Task<OrderDto> GetMineByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<OrderDto> GetAnyByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OrderDto> UpdateStatusAsync(Guid id, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default);
}

public interface IStatisticsService
{
    Task<DashboardStatsDto> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<RevenuePointDto>> GetRevenueAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TopProductDto>> GetTopProductsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TopClientDto>> GetTopClientsAsync(CancellationToken cancellationToken = default);
}
