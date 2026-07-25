using Photiphy.Application.Common.Authorization;
using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Features.UserManagement.Common;
using Photiphy.Domain.Identity;

namespace Photiphy.Application.Features.UserManagement.GetUserById;

public sealed record GetUserByIdQuery(Guid Id) : IRequest<UserResponse>, IRequireRole
{
    public Role RequiredRole => Role.Admin;
}
