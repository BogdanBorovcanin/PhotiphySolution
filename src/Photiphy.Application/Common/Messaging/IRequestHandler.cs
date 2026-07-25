namespace Photiphy.Application.Common.Messaging;

/// <summary>
/// Handles a single <typeparamref name="TRequest"/> and produces a
/// <typeparamref name="TResponse"/>. Each request type has exactly one handler.
/// </summary>
public interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
