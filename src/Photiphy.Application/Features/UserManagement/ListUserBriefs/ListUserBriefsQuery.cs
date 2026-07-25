using FluentValidation;
using Photiphy.Application.Common.Authorization;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Common.Pagination;
using Photiphy.Application.Features.UserManagement.Common;
using Photiphy.Domain.Identity;

namespace Photiphy.Application.Features.UserManagement.ListUserBriefs;

public sealed record ListUserBriefsQuery(PagedRequest Paging)
    : IRequest<PagedResponse<UserBriefResponse>>, IRequireRole
{
    public Role RequiredRole => Role.Admin;
}

public sealed class ListUserBriefsQueryValidator : AbstractValidator<ListUserBriefsQuery>
{
    public ListUserBriefsQueryValidator() =>
        RuleFor(query => query.Paging)
            .NotNull()
            .SetValidator(new PagedRequestValidator(UserSortFields.All));
}
