using Microsoft.Extensions.DependencyInjection;

namespace Photiphy.Application.Common.Messaging;

/// <summary>
/// Minimal mediator implementation. Resolves the single handler registered for
/// the concrete request type from the DI container and invokes it.
/// </summary>
internal sealed class Mediator(IServiceProvider serviceProvider) : ISender
{
    public Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Build the closed handler type for this concrete request, e.g.
        // IRequestHandler<ListUsersQuery, IReadOnlyList<UserDto>>.
        var handlerType = typeof(IRequestHandler<,>)
            .MakeGenericType(request.GetType(), typeof(TResponse));

        // `dynamic` lets the runtime bind to the strongly-typed Handle method
        // without manual reflection/MethodInfo.Invoke.
        dynamic handler = serviceProvider.GetRequiredService(handlerType);

        return handler.Handle((dynamic)request, cancellationToken);
    }
}
