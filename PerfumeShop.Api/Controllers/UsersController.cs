using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.Common.Models;
using PerfumeShop.Application.DTOs.Users;

namespace PerfumeShop.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class UsersController(IUserService userService, ICurrentUserService currentUserService) : ControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<UserDto>>>> GetAll(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<UserDto>>.Ok(await userService.GetUsersAsync(cancellationToken)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (currentUserService.Role != "Admin" && currentUserService.UserId != id)
        {
            return Forbid();
        }

        return Ok(ApiResponse<UserProfileDto>.Ok(await userService.GetByIdAsync(id, cancellationToken)));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> Update(Guid id, UpdateUserRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<UserProfileDto>.Ok(await userService.UpdateAsync(id, request, cancellationToken), "User updated."));

    [HttpPut("profile")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> UpdateProfile(UpdateProfileRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<UserProfileDto>.Ok(await userService.UpdateProfileAsync(request, cancellationToken), "Profile updated."));

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}/role")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> ChangeRole(Guid id, ChangeRoleRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<UserProfileDto>.Ok(await userService.SetRoleAsync(id, request, cancellationToken), "Role updated."));

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}/block")]
    public async Task<IActionResult> Block(Guid id, CancellationToken cancellationToken)
    {
        await userService.SetBlockStateAsync(id, true, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Blocked", "User blocked."));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}/unblock")]
    public async Task<IActionResult> Unblock(Guid id, CancellationToken cancellationToken)
    {
        await userService.SetBlockStateAsync(id, false, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Unblocked", "User unblocked."));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await userService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Deleted", "User deleted."));
    }
}
