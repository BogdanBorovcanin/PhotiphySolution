using Photiphy.Application.Common.Pagination;

namespace Photiphy.Application.Common.Interfaces;

/// <summary>
/// A user account as held by the identity provider. Neutral shape so the
/// Application layer does not depend on Keycloak's representation.
/// </summary>
public sealed record DirectoryUser(
    Guid Id,
    string Username,
    string? Email,
    string? FirstName,
    string? LastName,
    bool IsEnabled,
    bool IsEmailVerified,
    DateTime? CreatedAtUtc);

/// <summary>
/// Read access to the identity provider's user store. Users live in Keycloak,
/// not in our database, so this is the only way to enumerate them.
/// </summary>
public interface IUserDirectory
{
    /// <summary>
    /// Returns one page of users, honouring the search, sort and paging in
    /// <paramref name="request"/>. Sortable fields are those in
    /// <see cref="UserSortFields"/>.
    /// </summary>
    Task<PagedResponse<DirectoryUser>> SearchAsync(
        PagedRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Returns null when no user has that id.</summary>
    Task<DirectoryUser?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Realm role names granted to the user, as the provider reports them.</summary>
    Task<IReadOnlyList<string>> GetRoleNamesAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}

/// <summary>Fields <see cref="IUserDirectory.SearchAsync"/> can sort on.</summary>
public static class UserSortFields
{
    public const string Username = "username";
    public const string Email = "email";
    public const string FirstName = "firstName";
    public const string LastName = "lastName";
    public const string CreatedAt = "createdAt";

    public static readonly string[] All = [Username, Email, FirstName, LastName, CreatedAt];
}
