using Photiphy.Domain.Identity;

namespace Photiphy.Application.Common.Interfaces;

/// <summary>
/// Describes the user making the current request. Lets handlers reason about
/// the caller without depending on HTTP or the authentication scheme.
/// </summary>
public interface IUserContext
{
    /// <summary>Keycloak's "sub" claim, or null when the request is anonymous.</summary>
    Guid? UserId { get; }

    string? Email { get; }

    string? UserName { get; }

    bool IsAuthenticated { get; }

    /// <summary>
    /// Roles from the token that the application recognises. Claim values with
    /// no matching <see cref="Role"/> are ignored.
    /// </summary>
    IReadOnlyCollection<Role> Roles { get; }

    bool IsInRole(Role role);

    /// <summary>
    /// The authenticated user's id, or throws when the request is anonymous.
    /// Use in handlers that are only reachable behind [Authorize].
    /// </summary>
    Guid GetRequiredUserId();
}
