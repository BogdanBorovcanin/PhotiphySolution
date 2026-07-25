using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Photiphy.Infrastructure.Storage;

/// <summary>
/// Creates the configured bucket on startup if it does not exist yet, so a
/// fresh SeaweedFS volume works without manual setup.
/// </summary>
internal sealed class S3BucketInitializer(
    IAmazonS3 client,
    IOptions<S3StorageOptions> options,
    ILogger<S3BucketInitializer> logger) : IHostedService
{
    private readonly S3StorageOptions _options = options.Value;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            var buckets = await client.ListBucketsAsync(cancellationToken);
            var exists = buckets.Buckets?.Any(bucket =>
                string.Equals(bucket.BucketName, _options.BucketName, StringComparison.Ordinal)) ?? false;

            if (exists)
            {
                return;
            }

            await client.PutBucketAsync(
                new PutBucketRequest { BucketName = _options.BucketName },
                cancellationToken);

            logger.LogInformation("Created object storage bucket {Bucket}", _options.BucketName);
        }
        catch (Exception exception)
        {
            // Storage being briefly unavailable should not stop the API from booting;
            // uploads will surface the error instead.
            logger.LogError(exception, "Could not ensure bucket {Bucket} exists", _options.BucketName);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
