using System.Collections.Concurrent;

namespace Photiphy.Application.Common.Messaging;

/// <summary>
/// Minimal mediator implementation. For each concrete request type it builds
/// (and caches) a typed wrapper that resolves the handler plus its pipeline
/// behaviors from the DI container and executes them.
/// </summary>
internal sealed class Mediator(IServiceProvider serviceProvider) : ISender
{
    private static readonly ConcurrentDictionary<Type, object> WrapperCache = new();

    public Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var wrapper = (RequestHandlerWrapperBase<TResponse>)WrapperCache.GetOrAdd(
            request.GetType(),
            static (requestType, responseType) =>
            {
                var wrapperType = typeof(RequestHandlerWrapper<,>)
                    .MakeGenericType(requestType, responseType);
                return Activator.CreateInstance(wrapperType)!;
            },
            typeof(TResponse));

        return wrapper.Handle(request, serviceProvider, cancellationToken);
    }
}
