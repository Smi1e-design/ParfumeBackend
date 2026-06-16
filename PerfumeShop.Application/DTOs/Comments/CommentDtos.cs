namespace PerfumeShop.Application.DTOs.Comments;

public sealed class CommentDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public Guid PerfumeId { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsApproved { get; set; }
}

public sealed class CommentRequest
{
    public Guid PerfumeId { get; set; }
    public string Text { get; set; } = string.Empty;
}
