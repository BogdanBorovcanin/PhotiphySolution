namespace Photiphy.Domain.Identity;

/// <summary>
/// An access role the application recognises, as issued by the identity
/// provider. Strongly typed so role checks do not depend on claim strings
/// scattered through the codebase.
/// <para>
/// Distinct from <see cref="Enums.EmployeeRole"/>: that describes what someone
/// does inside a studio (photographer, editor), while this describes what they
/// are permitted to do in the system.
/// </para>
/// </summary>
public sealed class Role : IEquatable<Role>
{
    /// <summary>
    /// Claim value Keycloak emits for administrators. Exposed as a constant so
    /// it can also be used where an attribute needs a compile-time string.
    /// </summary>
    public const string AdminName = "photiphy-admin";

    public static readonly Role Admin = new(AdminName);

    private static readonly Role[] KnownRoles = [Admin];

    private Role(string name) => Name = name;

    public string Name { get; }

    public static IReadOnlyCollection<Role> All => KnownRoles;

    /// <summary>
    /// Maps a claim value onto a known role, or returns null when the value is
    /// not one the application models. Add new roles to <see cref="KnownRoles"/>
    /// for them to be recognised.
    /// </summary>
    public static Role? FromName(string? name) =>
        KnownRoles.SingleOrDefault(role =>
            string.Equals(role.Name, name, StringComparison.OrdinalIgnoreCase));

    public bool Equals(Role? other) =>
        other is not null && string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => Equals(obj as Role);

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Name);

    public override string ToString() => Name;

    public static bool operator ==(Role? left, Role? right) => Equals(left, right);

    public static bool operator !=(Role? left, Role? right) => !(left == right);
}
