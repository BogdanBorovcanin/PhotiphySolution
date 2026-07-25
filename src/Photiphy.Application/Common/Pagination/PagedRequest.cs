namespace Photiphy.Application.Common.Pagination;

/// <summary>
/// Paging and sorting parameters shared by every list endpoint. Bound straight
/// from the query string and passed into the corresponding query.
/// </summary>
public sealed record PagedRequest
{
    public const int MaxPageSize = 100;
    public const int DefaultPageSize = 20;

    /// <summary>One-based page number.</summary>
    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = DefaultPageSize;

    /// <summary>
    /// Field to sort by. Which values are accepted is decided per feature; null
    /// means the feature's natural order.
    /// </summary>
    public string? SortBy { get; init; }

    public SortDirection SortDirection { get; init; } = SortDirection.Ascending;

    /// <summary>Free-text filter; interpretation is left to the feature.</summary>
    public string? Search { get; init; }

    /// <summary>Number of items to skip to reach this page.</summary>
    public int Skip => (Page - 1) * PageSize;
}
