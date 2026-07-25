using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Pagination;

namespace Photiphy.Infrastructure.Identity;

/// <summary>
/// <see cref="IUserDirectory"/> over Keycloak's admin REST API.
/// </summary>
internal sealed class KeycloakUserDirectory(
    HttpClient httpClient,
    KeycloakAdminTokenProvider tokenProvider,
    IOptions<KeycloakAdminOptions> options) : IUserDirectory
{
    private readonly KeycloakAdminOptions _options = options.Value;

    private string AdminBase =>
        $"{_options.BaseUrl.TrimEnd('/')}/admin/realms/{_options.Realm}";

    public async Task<PagedResponse<DirectoryUser>> SearchAsync(
        PagedRequest request,
        CancellationToken cancellationToken = default)
    {
        var search = string.IsNullOrWhiteSpace(request.Search)
            ? string.Empty
            : $"&search={Uri.EscapeDataString(request.Search)}";

        // Keycloak orders users by username only, so pull a bounded window and
        // order it here. Sorting beyond MaxUsersToScan is not represented.
        var users = await GetAsync<List<KeycloakUser>>(
            $"{AdminBase}/users?first=0&max={_options.MaxUsersToScan}{search}",
            cancellationToken) ?? [];

        var totalCount = await GetAsync<int?>(
            $"{AdminBase}/users/count?{search.TrimStart('&')}",
            cancellationToken) ?? users.Count;

        var page = Sort(users, request)
            .Skip(request.Skip)
            .Take(request.PageSize)
            .Select(ToDirectoryUser)
            .ToList();

        return PagedResponse<DirectoryUser>.From(page, request, totalCount);
    }

    public async Task<DirectoryUser?> FindByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var user = await GetAsync<KeycloakUser>(
            $"{AdminBase}/users/{id}", cancellationToken, allowNotFound: true);

        return user is null ? null : ToDirectoryUser(user);
    }

    public async Task<IReadOnlyList<string>> GetRoleNamesAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var roles = await GetAsync<List<KeycloakRole>>(
            $"{AdminBase}/users/{id}/role-mappings/realm", cancellationToken, allowNotFound: true);

        return roles?.Select(role => role.Name).OrderBy(name => name).ToList() ?? [];
    }

    private static IEnumerable<KeycloakUser> Sort(List<KeycloakUser> users, PagedRequest request)
    {
        Func<KeycloakUser, object?> key = request.SortBy?.ToLowerInvariant() switch
        {
            UserSortFields.Email => user => user.Email,
            "firstname" => user => user.FirstName,
            "lastname" => user => user.LastName,
            "createdat" => user => user.CreatedTimestamp,
            _ => user => user.Username,
        };

        return request.SortDirection is SortDirection.Descending
            ? users.OrderByDescending(key)
            : users.OrderBy(key);
    }

    private static DirectoryUser ToDirectoryUser(KeycloakUser user) => new(
        user.Id,
        user.Username,
        user.Email,
        user.FirstName,
        user.LastName,
        user.Enabled,
        user.EmailVerified,
        user.CreatedTimestamp is { } ms
            ? DateTimeOffset.FromUnixTimeMilliseconds(ms).UtcDateTime
            : null);

    private async Task<T?> GetAsync<T>(
        string url,
        CancellationToken cancellationToken,
        bool allowNotFound = false)
    {
        using var message = new HttpRequestMessage(HttpMethod.Get, url);
        message.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer", await tokenProvider.GetAccessTokenAsync(cancellationToken));

        using var response = await httpClient.SendAsync(message, cancellationToken);

        if (allowNotFound && response.StatusCode is HttpStatusCode.NotFound)
        {
            return default;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
    }

    private sealed record KeycloakUser(
        [property: JsonPropertyName("id")] Guid Id,
        [property: JsonPropertyName("username")] string Username,
        [property: JsonPropertyName("email")] string? Email,
        [property: JsonPropertyName("firstName")] string? FirstName,
        [property: JsonPropertyName("lastName")] string? LastName,
        [property: JsonPropertyName("enabled")] bool Enabled,
        [property: JsonPropertyName("emailVerified")] bool EmailVerified,
        [property: JsonPropertyName("createdTimestamp")] long? CreatedTimestamp);

    private sealed record KeycloakRole(
        [property: JsonPropertyName("name")] string Name);
}
