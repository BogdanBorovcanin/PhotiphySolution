using System.Security.Claims;
using Photiphy.Application.Common.Exceptions;
using Photiphy.Application.Common.Interfaces;

namespace Photiphy.Api.Services;

/// <summary>
/// Reads the current user from the request's <see cref="ClaimsPrincipal"/>.
/// Lives in the API layer because it is an HTTP concern; the Application layer
/// only ever sees <see cref="IUserContext"/>.
/// </summary>
internal sealed class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    public Guid? UserId =>
        Guid.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    // Keycloak sends "preferred_username"; ClaimTypes.Name is its default mapping.
    public string? UserName =>
        Principal?.FindFirstValue("preferred_username") ?? Principal?.FindFirstValue(ClaimTypes.Name);

    public string? Email =>
        Principal?.FindFirstValue(ClaimTypes.Email) ?? Principal?.FindFirstValue("email");

    public IReadOnlyCollection<string> Roles =>
        Principal?.FindAll(ClaimTypes.Role).Select(claim => claim.Value).Distinct().ToArray() ?? [];

    public bool IsInRole(string role) => Principal?.IsInRole(role) ?? false;

    public Guid GetRequiredUserId() =>
        UserId ?? throw new UnauthorizedException();
}
