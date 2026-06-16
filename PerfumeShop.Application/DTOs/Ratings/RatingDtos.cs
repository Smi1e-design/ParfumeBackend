namespace PerfumeShop.Application.DTOs.Ratings;

public sealed class RatingRequest
{
    public Guid PerfumeId { get; set; }
    public int Value { get; set; }
}

public sealed class RatingSummaryDto
{
    public Guid PerfumeId { get; set; }
    public double AverageRating { get; set; }
    public int TotalRatings { get; set; }
}
