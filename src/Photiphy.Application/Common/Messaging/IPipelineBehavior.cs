namespace Photiphy.Application.Common.Messaging;

/// <summary>
/// Represents the continuation of the pipeline: calls the next behavior or,
/// when the chain is exhausted, the request handler itself.
/// </summary>
public delegate Task<TResponse> RequestHandlerDelegate<TResponse>();

/// <summary>
/// A cross-cutting step (validation, logging, transactions, ...) that wraps the
/// handler for a request. Behaviors execute in registration order, each
/// deciding whether and when to invoke <paramref name="next"/>.
/// </summary>
public interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken);
}
