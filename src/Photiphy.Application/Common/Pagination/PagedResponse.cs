namespace Photiphy.Application.Common.Pagination;

/// <summary>
/// Standard envelope returned by every list endpoint.
/// </summary>
public sealed record PagedResponse<T>
{
    public required IReadOnlyList<T> Items { get; init; }

    public required int Page { get; init; }

    public required int PageSize { get; init; }

    /// <summary>Total items matching the request, across all pages.</summary>
    public required int TotalCount { get; init; }

    public int TotalPages => PageSize > 0
        ? (int)Math.Ceiling(TotalCount / (double)PageSize)
        : 0;

    public bool HasPreviousPage => Page > 1;

    public bool HasNextPage => Page < TotalPages;

    public static PagedResponse<T> From(IReadOnlyList<T> items, PagedRequest request, int totalCount) =>
        new()
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
        };

    /// <summary>Projects the items while keeping the paging metadata intact.</summary>
    public PagedResponse<TOther> Map<TOther>(Func<T, TOther> selector) =>
        new()
        {
            Items = [.. Items.Select(selector)],
            Page = Page,
            PageSize = PageSize,
            TotalCount = TotalCount,
        };
}
