using Microsoft.EntityFrameworkCore;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;

namespace Photiphy.Application.Features.UserManagement.ListUsers;

internal sealed class ListUsersHandler(IApplicationDbContext context)
    : IRequestHandler<ListUsersQuery, IReadOnlyList<UserDto>>
{
    public async Task<IReadOnlyList<UserDto>> Handle(
        ListUsersQuery request,
        CancellationToken cancellationToken)
    {
        return await context.Users
            .OrderBy(user => user.CreatedAtUtc)
            .Select(user => new UserDto(user.Id, user.Email, user.FullName, user.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
