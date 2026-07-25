namespace Photiphy.Infrastructure.Identity;

public sealed class KeycloakAdminOptions
{
    public const string SectionName = "KeycloakAdmin";

    /// <summary>Base URL of the Keycloak server, e.g. http://keycloak:8080.</summary>
    public string BaseUrl { get; set; } = string.Empty;

    public string Realm { get; set; } = string.Empty;

    /// <summary>Confidential client with a service account that may read users.</summary>
    public string ClientId { get; set; } = string.Empty;

    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>
    /// Upper bound on how many users are fetched to satisfy one sorted page.
    /// Keycloak's user endpoint only orders by username, so any other sort is
    /// applied in memory over this window.
    /// </summary>
    public int MaxUsersToScan { get; set; } = 1000;
}
