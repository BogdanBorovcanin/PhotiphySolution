using Photiphy.Application.Common.Messaging;

namespace Photiphy.Application.Features.UserManagement.ListUsers;

public sealed record ListUsersQuery : IRequest<IReadOnlyList<UserDto>>;
