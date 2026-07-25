using Photiphy.Domain.Common.Exceptions;

namespace Photiphy.Application.Common.Exceptions;

/// <summary>
/// Thrown when an authenticated user lacks permission for an operation.
/// Maps to HTTP 403.
/// </summary>
public sealed class ForbiddenAccessException : PhotiphyException
{
    public ForbiddenAccessException(string message = "You do not have permission to perform this action.")
        : base(message)
    {
    }
}
