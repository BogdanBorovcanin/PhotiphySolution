namespace Photiphy.Domain.Common.Exceptions;

/// <summary>
/// Base type for every exception intentionally thrown by the application.
/// The global exception handler treats these as expected, client-facing errors
/// (their message is safe to return), while any other exception is a 500.
/// </summary>
public abstract class PhotiphyException : Exception
{
    protected PhotiphyException(string message)
        : base(message)
    {
    }

    protected PhotiphyException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
