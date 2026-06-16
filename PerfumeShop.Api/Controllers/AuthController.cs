using Microsoft.AspNetCore.Mvc;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.Common.Models;
using PerfumeShop.Application.DTOs.Auth;

namespace PerfumeShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(RegisterRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<AuthResponseDto>.Ok(await authService.RegisterAsync(request, cancellationToken), "Registration successful."));

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(LoginRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<AuthResponseDto>.Ok(await authService.LoginAsync(request, cancellationToken), "Login successful."));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        await authService.LogoutAsync(request, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Logged out", "Logout successful."));
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Refresh(RefreshTokenRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<AuthResponseDto>.Ok(await authService.RefreshTokenAsync(request, cancellationToken), "Token refreshed."));
}
