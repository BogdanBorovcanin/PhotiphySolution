using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Photiphy.Application.Common.Behaviors;
using Photiphy.Application.Common.Messaging;

namespace Photiphy.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the mediator, its pipeline behaviors, and auto-discovers every
    /// <see cref="IRequestHandler{TRequest,TResponse}"/> and FluentValidation
    /// validator in this assembly.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ISender, Mediator>();

        var assembly = typeof(DependencyInjection).Assembly;
        var handlerInterface = typeof(IRequestHandler<,>);

        var handlerRegistrations = assembly.GetTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false })
            .SelectMany(type => type.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterface)
                .Select(i => new { Service = i, Implementation = type }));

        foreach (var registration in handlerRegistrations)
        {
            services.AddScoped(registration.Service, registration.Implementation);
        }

        // Pipeline behaviors run in registration order: authorize before
        // validating, so an unauthorised caller learns nothing about the input.
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
