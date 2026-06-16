using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Application.Common.Models;
using PerfumeShop.Application.DTOs.Comments;

namespace PerfumeShop.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class CommentsController(ICommentService commentService) : ControllerBase
{
    [HttpGet("comments/perfume/{id:guid}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<CommentDto>>>> GetByPerfume(Guid id, [FromQuery] bool includePendingForOwner, CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<CommentDto>>.Ok(await commentService.GetByPerfumeAsync(id, includePendingForOwner, cancellationToken)));

    [Authorize]
    [HttpPost("comments")]
    public async Task<ActionResult<ApiResponse<CommentDto>>> Create(CommentRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<CommentDto>.Ok(await commentService.CreateAsync(request, cancellationToken), "Comment submitted for moderation."));

    [Authorize]
    [HttpPut("comments/{id:guid}")]
    public async Task<ActionResult<ApiResponse<CommentDto>>> Update(Guid id, CommentRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<CommentDto>.Ok(await commentService.UpdateAsync(id, request, cancellationToken), "Comment updated."));

    [Authorize]
    [HttpDelete("comments/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await commentService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Deleted", "Comment deleted."));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin/comments")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<CommentDto>>>> GetPending(CancellationToken cancellationToken) =>
        Ok(ApiResponse<IReadOnlyCollection<CommentDto>>.Ok(await commentService.GetPendingAsync(cancellationToken)));

    [Authorize(Roles = "Admin")]
    [HttpPut("admin/comments/{id:guid}/approve")]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        await commentService.ApproveAsync(id, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Approved", "Comment approved."));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("admin/comments/{id:guid}")]
    public async Task<IActionResult> DeleteAdmin(Guid id, CancellationToken cancellationToken)
    {
        await commentService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<string>.Ok("Deleted", "Comment deleted."));
    }
}
