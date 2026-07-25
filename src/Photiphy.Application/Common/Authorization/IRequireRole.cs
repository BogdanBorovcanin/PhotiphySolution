using Photiphy.Domain.Identity;

namespace Photiphy.Application.Common.Authorization;

/// <summary>
/// Marks a request that only holders of <see cref="RequiredRole"/> may send.
/// Enforced centrally by the authorization pipeline behavior, so the rule lives
/// with the request rather than in a controller attribute.
/// </summary>
public interface IRequireRole
{
    Role RequiredRole { get; }
}
