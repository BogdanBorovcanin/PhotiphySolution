namespace Photiphy.Application.Features.UserManagement.ListUsers;

public sealed record UserDto(Guid Id, string Email, string FullName, DateTime CreatedAtUtc);
