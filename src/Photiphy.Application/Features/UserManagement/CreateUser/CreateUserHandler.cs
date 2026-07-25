using Microsoft.EntityFrameworkCore;
using Photiphy.Application.Common.Exceptions;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;
using Photiphy.Domain.Entities;

namespace Photiphy.Application.Features.UserManagement.CreateUser;

internal sealed class CreateUserHandler(IApplicationDbContext context)
    : IRequestHandler<CreateUserCommand, Guid>
{
    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var emailTaken = await context.Users
            .AnyAsync(user => user.Email == request.Email, cancellationToken);

        if (emailTaken)
        {
            throw new ConflictException($"A user with email '{request.Email}' already exists.");
        }

        var user = new User
        {
            Email = request.Email,
            FullName = request.FullName,
        };

        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
