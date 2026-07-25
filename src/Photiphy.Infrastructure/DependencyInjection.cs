using Amazon.Runtime;
using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Infrastructure.Identity;
using Photiphy.Infrastructure.Persistence;
using Photiphy.Infrastructure.Persistence.Interceptors;
using Photiphy.Infrastructure.Storage;

namespace Photiphy.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "Connection string 'Default' was not found.");

        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<ApplicationDbContext>((provider, options) =>
            options
                .UseNpgsql(connectionString)
                .AddInterceptors(provider.GetRequiredService<AuditableEntityInterceptor>()));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        services.AddObjectStorage(configuration);
        services.AddUserDirectory(configuration);

        return services;
    }

    private static IServiceCollection AddUserDirectory(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<KeycloakAdminOptions>(
            configuration.GetSection(KeycloakAdminOptions.SectionName));

        services.AddHttpClient(KeycloakAdminTokenProvider.HttpClientName);
        // Singleton so the cached service-account token is shared across requests.
        services.AddSingleton<KeycloakAdminTokenProvider>();
        services.AddHttpClient<IUserDirectory, KeycloakUserDirectory>();

        return services;
    }

    private static IServiceCollection AddObjectStorage(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(S3StorageOptions.SectionName);
        services.Configure<S3StorageOptions>(section);

        var options = section.Get<S3StorageOptions>()
            ?? throw new InvalidOperationException(
                $"Configuration section '{S3StorageOptions.SectionName}' is missing.");

        services.AddSingleton<IAmazonS3>(_ => new AmazonS3Client(
            new BasicAWSCredentials(options.AccessKey, options.SecretKey),
            new AmazonS3Config
            {
                ServiceURL = options.ServiceUrl,
                AuthenticationRegion = options.Region,
                // SeaweedFS exposes buckets as paths, not as virtual hosts.
                ForcePathStyle = true,
            }));

        services.AddScoped<IFileStorage, S3FileStorage>();
        services.AddHostedService<S3BucketInitializer>();

        return services;
    }
}
