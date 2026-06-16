using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PerfumeShop.Application.Common.Exceptions;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.DTOs.Auth;
using PerfumeShop.Domain.Entities;
using PerfumeShop.Infrastructure.Configuration;
using PerfumeShop.Infrastructure.Persistence;

namespace PerfumeShop.Infrastructure.Services;

public sealed class AuthService(
    PerfumeShopDbContext dbContext,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IValidator<RegisterRequest> registerValidator,
    IValidator<LoginRequest> loginValidator,
    IValidator<RefreshTokenRequest> refreshValidator,
    IOptions<JwtOptions> jwtOptions) : IAuthService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        await registerValidator.ValidateAndThrowAsync(request, cancellationToken);

        var email = request.Email.Trim().ToLowerInvariant();
        if (await dbContext.Users.AnyAsync(x => x.Email == email, cancellationToken))
        {
            throw new AppException("A user with this email already exists.", 409);
        }

        var clientRole = await dbContext.Roles.FirstAsync(x => x.Name == "Client", cancellationToken);
        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            PasswordHash = passwordHasher.Hash(request.Password),
            PhoneNumber = request.PhoneNumber.Trim(),
            Address = request.Address.Trim(),
            RoleId = clientRole.Id,
            Role = clientRole,
            Cart = new Cart()
        };

        await dbContext.Users.AddAsync(user, cancellationToken);
        var refreshToken = CreateRefreshToken(user.Id);
        await dbContext.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return BuildResponse(user, clientRole.Name, refreshToken.Token);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        await loginValidator.ValidateAndThrowAsync(request, cancellationToken);

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await dbContext.Users
            .Include(x => x.Role)
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken)
            ?? throw new AppException("Invalid email or password.", 401);

        if (user.IsBlocked)
        {
            throw new AppException("This account has been blocked.", 403);
        }

        if (!passwordHasher.Verify(user.PasswordHash, request.Password))
        {
            throw new AppException("Invalid email or password.", 401);
        }

        var refreshToken = CreateRefreshToken(user.Id);
        await dbContext.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return BuildResponse(user, user.Role!.Name, refreshToken.Token);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        await refreshValidator.ValidateAndThrowAsync(request, cancellationToken);

        var token = await dbContext.RefreshTokens
            .Include(x => x.User)
            .ThenInclude(user => user!.Role)
            .FirstOrDefaultAsync(x => x.Token == request.RefreshToken, cancellationToken)
            ?? throw new AppException("Invalid refresh token.", 401);

        if (token.IsExpired || token.IsRevoked)
        {
            throw new AppException("Refresh token is no longer valid.", 401);
        }

        token.RevokedAt = DateTime.UtcNow;
        var newRefreshToken = CreateRefreshToken(token.UserId);
        await dbContext.RefreshTokens.AddAsync(newRefreshToken, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return BuildResponse(token.User!, token.User!.Role!.Name, newRefreshToken.Token);
    }

    public async Task LogoutAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        await refreshValidator.ValidateAndThrowAsync(request, cancellationToken);

        var token = await dbContext.RefreshTokens.FirstOrDefaultAsync(x => x.Token == request.RefreshToken, cancellationToken);
        if (token is null)
        {
            return;
        }

        token.RevokedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private RefreshToken CreateRefreshToken(Guid userId) =>
        new()
        {
            UserId = userId,
            Token = tokenService.GenerateRefreshToken(),
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays)
        };

    private AuthResponseDto BuildResponse(User user, string role, string refreshToken) =>
        new()
        {
            AccessToken = tokenService.GenerateAccessToken(user.Id, user.Email, role),
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenMinutes),
            User = new UserSessionDto
            {
                Id = user.Id,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                Role = role
            }
        };
}
