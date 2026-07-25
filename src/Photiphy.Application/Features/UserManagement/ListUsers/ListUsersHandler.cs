using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Common.Pagination;
using Photiphy.Application.Features.UserManagement.Common;

namespace Photiphy.Application.Features.UserManagement.ListUsers;

internal sealed class ListUsersHandler(IUserDirectory directory)
    : IRequestHandler<ListUsersQuery, PagedResponse<UserResponse>>
{
    public async Task<PagedResponse<UserResponse>> Handle(
        ListUsersQuery request,
        CancellationToken cancellationToken)
    {
        var page = await directory.SearchAsync(request.Paging, cancellationToken);

        // Roles are a per-user lookup in the provider, so fetch them
        // concurrently for the page rather than one after another.
        var roles = await Task.WhenAll(page.Items.Select(user =>
            directory.GetRoleNamesAsync(user.Id, cancellationToken)));

        var items = page.Items
            .Select((user, index) => UserResponse.From(user, roles[index]))
            .ToList();

        return PagedResponse<UserResponse>.From(items, request.Paging, page.TotalCount);
    }
}
