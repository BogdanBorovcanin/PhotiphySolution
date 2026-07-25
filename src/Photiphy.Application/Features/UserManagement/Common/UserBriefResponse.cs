using Photiphy.Application.Common.Interfaces;

namespace Photiphy.Application.Features.UserManagement.Common;

/// <summary>
/// Minimal view of a user, for pickers and reference lists. Deliberately cheap:
/// unlike <see cref="UserResponse"/> it needs no per-user role lookup.
/// </summary>
public sealed record UserBriefResponse(Guid Id, string DisplayName, string? Email)
{
    public static UserBriefResponse From(DirectoryUser user) =>
        new(user.Id, BuildDisplayName(user), user.Email);

    internal static string BuildDisplayName(DirectoryUser user)
    {
        var fullName = string.Join(' ', new[] { user.FirstName, user.LastName }
            .Where(part => !string.IsNullOrWhiteSpace(part)));

        return string.IsNullOrWhiteSpace(fullName) ? user.Username : fullName;
    }
}
