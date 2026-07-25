namespace Photiphy.Api.Authentication;

public sealed class KeycloakOptions
{
    public const string SectionName = "Keycloak";

    /// <summary>
    /// Realm URL as it appears in the token's "iss" claim, e.g.
    /// http://localhost:8081/realms/photiphy.
    /// </summary>
    public string Authority { get; set; } = string.Empty;

    /// <summary>
    /// Where the API fetches the OpenID configuration. Inside Docker this points
    /// at the container hostname (http://keycloak:8080/...) while
    /// <see cref="Authority"/> stays the browser-facing URL, so issuer
    /// validation still matches the token.
    /// </summary>
    public string? MetadataAddress { get; set; }

    /// <summary>Expected "aud" claim; the realm adds it via an audience mapper.</summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>Disabled for local HTTP Keycloak; must stay true in production.</summary>
    public bool RequireHttpsMetadata { get; set; } = true;
}
