using Photiphy.Application.Common.Messaging;

namespace Photiphy.Application.Features.UserManagement.CreateUser;

public sealed record CreateUserCommand(string Email, string FullName) : IRequest<Guid>;
