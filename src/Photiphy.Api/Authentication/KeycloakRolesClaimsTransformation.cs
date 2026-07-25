using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;

namespace Photiphy.Api.Authentication;

/// <summary>
/// Keycloak emits roles as a nested JSON object ("realm_access": { "roles": [...] })
/// rather than individual role claims, so [Authorize(Roles = ...)] and
/// IsInRole would not see them. This flattens realm roles — and the roles of the
/// configured client — into standard <see cref="ClaimTypes.Role"/> claims.
/// </summary>
public sealed class KeycloakRolesClaimsTransformation(IConfiguration configuration) : IClaimsTransformation
{
    private const string RealmAccessClaim = "realm_access";
    private const string ResourceAccessClaim = "resource_access";

    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not ClaimsIdentity { IsAuthenticated: true } identity)
        {
            return Task.FromResult(principal);
        }

        var audience = configuration[$"{KeycloakOptions.SectionName}:Audience"];

        foreach (var role in ExtractRealmRoles(principal).Concat(ExtractClientRoles(principal, audience)))
        {
            // Guard against re-adding on repeated transformation calls.
            if (!identity.HasClaim(ClaimTypes.Role, role))
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, role));
            }
        }

        return Task.FromResult(principal);
    }

    private static IEnumerable<string> ExtractRealmRoles(ClaimsPrincipal principal)
    {
        var realmAccess = principal.FindFirst(RealmAccessClaim)?.Value;
        return realmAccess is null ? [] : ReadRoles(realmAccess);
    }

    private static IEnumerable<string> ExtractClientRoles(ClaimsPrincipal principal, string? clientId)
    {
        if (string.IsNullOrWhiteSpace(clientId))
        {
            return [];
        }

        var resourceAccess = principal.FindFirst(ResourceAccessClaim)?.Value;
        if (resourceAccess is null)
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(resourceAccess);
            return document.RootElement.TryGetProperty(clientId, out var client)
                ? ReadRolesFrom(client)
                : [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static IEnumerable<string> ReadRoles(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            return ReadRolesFrom(document.RootElement);
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static List<string> ReadRolesFrom(JsonElement element)
    {
        if (!element.TryGetProperty("roles", out var roles) || roles.ValueKind is not JsonValueKind.Array)
        {
            return [];
        }

        return roles.EnumerateArray()
            .Where(role => role.ValueKind is JsonValueKind.String)
            .Select(role => role.GetString()!)
            .ToList();
    }
}
