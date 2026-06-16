using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PerfumeShop.Application.Common.Exceptions;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.DTOs.Users;
using PerfumeShop.Infrastructure.Persistence;

namespace PerfumeShop.Infrastructure.Services;

public sealed class UserService(
    PerfumeShopDbContext dbContext,
    IMapper mapper,
    ICurrentUserService currentUserService,
    IValidator<UpdateProfileRequest> profileValidator,
    IValidator<ChangeRoleRequest> roleValidator) : IUserService
{
    public async Task<IReadOnlyCollection<UserDto>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await dbContext.Users
            .AsNoTracking()
            .Include(x => x.Role)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return mapper.Map<IReadOnlyCollection<UserDto>>(users);
    }

    public async Task<UserProfileDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(x => x.Role)
            .Include(x => x.Orders)
            .Include(x => x.Favorites)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("User not found.", 404);

        return mapper.Map<UserProfileDto>(user);
    }

    public async Task<UserProfileDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        await profileValidator.ValidateAndThrowAsync(new UpdateProfileRequest
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address
        }, cancellationToken);

        var user = await dbContext.Users
            .Include(x => x.Role)
            .Include(x => x.Orders)
            .Include(x => x.Favorites)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("User not found.", 404);

        Apply(user, request);
        await dbContext.SaveChangesAsync(cancellationToken);
        return mapper.Map<UserProfileDto>(user);
    }

    public async Task<UserProfileDto> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        await profileValidator.ValidateAndThrowAsync(request, cancellationToken);
        var userId = currentUserService.UserId ?? throw new AppException("User context unavailable.", 401);
        return await UpdateAsync(userId, request, cancellationToken);
    }

    public async Task<UserProfileDto> SetRoleAsync(Guid id, ChangeRoleRequest request, CancellationToken cancellationToken = default)
    {
        await roleValidator.ValidateAndThrowAsync(request, cancellationToken);
        var role = await dbContext.Roles.FirstAsync(x => x.Name == request.Role, cancellationToken);
        var user = await dbContext.Users
            .Include(x => x.Role)
            .Include(x => x.Orders)
            .Include(x => x.Favorites)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("User not found.", 404);

        user.RoleId = role.Id;
        user.Role = role;
        await dbContext.SaveChangesAsync(cancellationToken);
        return mapper.Map<UserProfileDto>(user);
    }

    public async Task SetBlockStateAsync(Guid id, bool isBlocked, CancellationToken cancellationToken = default)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("User not found.", 404);

        user.IsBlocked = isBlocked;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("User not found.", 404);
        dbContext.Users.Remove(user);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static void Apply(Domain.Entities.User user, UpdateUserRequest request)
    {
        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.PhoneNumber = request.PhoneNumber.Trim();
        user.Address = request.Address.Trim();
    }
}
