using FluentValidation;

namespace Photiphy.Application.Common.Pagination;

/// <summary>
/// Shared paging rules, applied to a query's paging property with
/// <c>RuleFor(q =&gt; q.Paging).SetValidator(new PagedRequestValidator(fields))</c>.
/// Each feature passes the fields it can actually sort on, so an unsupported
/// SortBy fails loudly instead of being silently ignored.
/// </summary>
public class PagedRequestValidator : AbstractValidator<PagedRequest>
{
    /// <summary>Used when resolved from the container; permits no sorting.</summary>
    public PagedRequestValidator()
        : this([])
    {
    }

    public PagedRequestValidator(string[] allowedSortFields)
    {
        RuleFor(request => request.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(request => request.PageSize)
            .GreaterThanOrEqualTo(1)
            .LessThanOrEqualTo(PagedRequest.MaxPageSize)
            .WithMessage($"Page size must not exceed {PagedRequest.MaxPageSize}.");

        RuleFor(request => request.Search)
            .MaximumLength(200);

        RuleFor(request => request.SortBy)
            .Must(sortBy => sortBy is null
                || allowedSortFields.Contains(sortBy, StringComparer.OrdinalIgnoreCase))
            .WithMessage(allowedSortFields.Length > 0
                ? $"Sort by must be one of: {string.Join(", ", allowedSortFields)}."
                : "Sorting is not supported for this list.");
    }
}
