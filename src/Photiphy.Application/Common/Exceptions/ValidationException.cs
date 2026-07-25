using Photiphy.Domain.Common.Exceptions;

namespace Photiphy.Application.Common.Exceptions;

/// <summary>
/// Thrown when input fails validation. Carries the per-field errors so the
/// handler can surface them as an HTTP 400 validation problem response.
/// </summary>
public sealed class ValidationException : PhotiphyException
{
    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    public ValidationException(string propertyName, string errorMessage)
        : this(new Dictionary<string, string[]> { [propertyName] = [errorMessage] })
    {
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
