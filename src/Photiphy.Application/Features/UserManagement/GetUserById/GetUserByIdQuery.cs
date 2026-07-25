using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Features.UserManagement.ListUsers;

namespace Photiphy.Application.Features.UserManagement.GetUserById;

public sealed record GetUserByIdQuery(Guid Id) : IRequest<UserDto>;
