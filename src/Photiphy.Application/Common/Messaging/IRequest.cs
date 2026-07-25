namespace Photiphy.Application.Common.Messaging;

/// <summary>
/// Marker interface for a request (command or query) that produces a
/// response of type <typeparamref name="TResponse"/> when sent through the mediator.
/// </summary>
public interface IRequest<TResponse>;
