using Microsoft.Extensions.DependencyInjection;

namespace Photiphy.Application.Common.Messaging;

/// <summary>
/// Non-generic entry point so <see cref="Mediator"/> can invoke a strongly-typed
/// wrapper it built for the request's concrete type.
/// </summary>
internal abstract class RequestHandlerWrapperBase<TResponse>
{
    public abstract Task<TResponse> Handle(
        IRequest<TResponse> request,
        IServiceProvider serviceProvider,
        CancellationToken cancellationToken);
}

/// <summary>
/// Resolves the handler and every pipeline behavior for a concrete request type
/// and composes them into a single execution chain.
/// </summary>
internal sealed class RequestHandlerWrapper<TRequest, TResponse> : RequestHandlerWrapperBase<TResponse>
    where TRequest : IRequest<TResponse>
{
    public override Task<TResponse> Handle(
        IRequest<TResponse> request,
        IServiceProvider serviceProvider,
        CancellationToken cancellationToken)
    {
        var handler = serviceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();

        RequestHandlerDelegate<TResponse> pipeline =
            () => handler.Handle((TRequest)request, cancellationToken);

        // Wrap the handler with each behavior in reverse so the first-registered
        // behavior ends up as the outermost call.
        var behaviors = serviceProvider
            .GetServices<IPipelineBehavior<TRequest, TResponse>>()
            .Reverse();

        foreach (var behavior in behaviors)
        {
            var next = pipeline;
            pipeline = () => behavior.Handle((TRequest)request, next, cancellationToken);
        }

        return pipeline();
    }
}
