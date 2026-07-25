using Microsoft.Extensions.DependencyInjection;
using Photiphy.Application.Common.Messaging;

namespace Photiphy.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the mediator and auto-discovers every <see cref="IRequestHandler{TRequest,TResponse}"/>
    /// implementation in this assembly.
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

        return services;
    }
}
