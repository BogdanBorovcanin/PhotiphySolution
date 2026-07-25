using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Photiphy.Api.Authentication;

public static class AuthenticationExtensions
{
    /// <summary>
    /// Configures JWT bearer validation against a Keycloak realm and the
    /// authorization policies used by the controllers.
    /// </summary>
    public static IServiceCollection AddKeycloakAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(KeycloakOptions.SectionName);
        services.Configure<KeycloakOptions>(section);

        var options = section.Get<KeycloakOptions>()
            ?? throw new InvalidOperationException(
                $"Configuration section '{KeycloakOptions.SectionName}' is missing.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(jwt =>
            {
                jwt.Authority = options.Authority;
                jwt.Audience = options.Audience;
                jwt.RequireHttpsMetadata = options.RequireHttpsMetadata;

                // Lets the API reach Keycloak over the Docker network while the
                // token's issuer stays the browser-facing URL.
                if (!string.IsNullOrWhiteSpace(options.MetadataAddress))
                {
                    jwt.MetadataAddress = options.MetadataAddress;
                }

                // Maps standard JWT claims onto ClaimTypes.* (sub -> NameIdentifier).
                jwt.MapInboundClaims = true;

                jwt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = options.Authority,
                    ValidateAudience = true,
                    ValidAudience = options.Audience,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = "preferred_username",
                    RoleClaimType = ClaimTypes.Role,
                };
            });

        // Flattens Keycloak's nested realm_access/resource_access roles.
        services.AddSingleton<IClaimsTransformation, KeycloakRolesClaimsTransformation>();

        services.AddAuthorization();

        return services;
    }
}
