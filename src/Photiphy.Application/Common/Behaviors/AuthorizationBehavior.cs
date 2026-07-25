using Photiphy.Application.Common.Authorization;
using Photiphy.Application.Common.Exceptions;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Application.Common.Messaging;

namespace Photiphy.Application.Common.Behaviors;

/// <summary>
/// Enforces <see cref="IRequireRole"/> before a handler runs. Registered ahead
/// of validation so an unauthorised caller never learns which fields are
/// invalid.
/// </summary>
internal sealed class AuthorizationBehavior<TRequest, TResponse>(IUserContext userContext)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is IRequireRole restricted)
        {
            if (!userContext.IsAuthenticated)
            {
                throw new UnauthorizedException();
            }

            if (!userContext.IsInRole(restricted.RequiredRole))
            {
                throw new ForbiddenAccessException(
                    $"This action requires the {restricted.RequiredRole} role.");
            }
        }

        return next();
    }
}
