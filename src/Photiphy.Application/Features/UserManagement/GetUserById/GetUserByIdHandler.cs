using Microsoft.EntityFrameworkCore;
using Photiphy.Application.Common.Exceptions;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Features.UserManagement.ListUsers;
using Photiphy.Domain.Entities;

namespace Photiphy.Application.Features.UserManagement.GetUserById;

internal sealed class GetUserByIdHandler(IApplicationDbContext context)
    : IRequestHandler<GetUserByIdQuery, UserDto>
{
    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .Where(user => user.Id == request.Id)
            .Select(user => new UserDto(user.Id, user.Email, user.FullName, user.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);

        return user ?? throw new NotFoundException(nameof(User), request.Id);
    }
}
