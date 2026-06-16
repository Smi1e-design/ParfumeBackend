namespace PerfumeShop.Application.Common.Models;

public sealed class PerfumeQueryParameters
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public string? Search { get; set; }
    public string? Brand { get; set; }
    public string? Category { get; set; }
    public string? Gender { get; set; }
    public string? Season { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SortBy { get; set; }
}
