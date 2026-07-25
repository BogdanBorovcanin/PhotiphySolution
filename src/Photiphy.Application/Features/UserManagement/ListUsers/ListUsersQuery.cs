using FluentValidation;
using Photiphy.Application.Common.Authorization;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Common.Pagination;
using Photiphy.Application.Features.UserManagement.Common;
using Photiphy.Domain.Identity;

namespace Photiphy.Application.Features.UserManagement.ListUsers;

public sealed record ListUsersQuery(PagedRequest Paging)
    : IRequest<PagedResponse<UserResponse>>, IRequireRole
{
    public Role RequiredRole => Role.Admin;
}

public sealed class ListUsersQueryValidator : AbstractValidator<ListUsersQuery>
{
    public ListUsersQueryValidator() =>
        RuleFor(query => query.Paging)
            .NotNull()
            .SetValidator(new PagedRequestValidator(UserSortFields.All));
}
