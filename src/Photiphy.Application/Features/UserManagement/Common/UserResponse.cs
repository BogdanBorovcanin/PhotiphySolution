using Photiphy.Application.Common.Interfaces;

namespace Photiphy.Application.Features.UserManagement.Common;

/// <summary>Full view of a user, including the roles they hold.</summary>
public sealed record UserResponse(
    Guid Id,
    string Username,
    string? Email,
    string? FirstName,
    string? LastName,
    string DisplayName,
    bool IsEnabled,
    bool IsEmailVerified,
    DateTime? CreatedAtUtc,
    IReadOnlyList<string> Roles)
{
    public static UserResponse From(DirectoryUser user, IReadOnlyList<string> roles) =>
        new(
            user.Id,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            UserBriefResponse.BuildDisplayName(user),
            user.IsEnabled,
            user.IsEmailVerified,
            user.CreatedAtUtc,
            roles);
}
