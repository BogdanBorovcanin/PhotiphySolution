using Photiphy.Domain.Common.Exceptions;

namespace Photiphy.Application.Common.Exceptions;

/// <summary>
/// Thrown when a request conflicts with the current state of a resource,
/// e.g. a uniqueness violation. Maps to HTTP 409.
/// </summary>
public sealed class ConflictException : PhotiphyException
{
    public ConflictException(string message)
        : base(message)
    {
    }
}
