namespace Photiphy.Application.Common.Messaging;

/// <summary>
/// Entry point of the mediator. Controllers depend on this abstraction and
/// dispatch requests without knowing which handler will process them.
/// </summary>
public interface ISender
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}
