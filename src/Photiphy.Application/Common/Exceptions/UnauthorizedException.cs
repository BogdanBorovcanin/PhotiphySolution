using Photiphy.Domain.Common.Exceptions;

namespace Photiphy.Application.Common.Exceptions;

/// <summary>
/// Thrown when an operation requires an authenticated user but the request is
/// anonymous. Maps to HTTP 401.
/// </summary>
public sealed class UnauthorizedException : PhotiphyException
{
    public UnauthorizedException(string message = "Authentication is required to perform this action.")
        : base(message)
    {
    }
}
