using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using Photiphy.Application.Common.Interfaces;

namespace Photiphy.Infrastructure.Storage;

/// <summary>
/// <see cref="IFileStorage"/> backed by any S3-compatible service; here the
/// SeaweedFS S3 gateway.
/// </summary>
internal sealed class S3FileStorage(IAmazonS3 client, IOptions<S3StorageOptions> options) : IFileStorage
{
    private readonly S3StorageOptions _options = options.Value;

    public async Task UploadAsync(
        string key,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var request = new PutObjectRequest
        {
            BucketName = _options.BucketName,
            Key = key,
            InputStream = content,
            ContentType = contentType,
            // SeaweedFS does not support streaming chunked signatures.
            UseChunkEncoding = false,
        };

        await client.PutObjectAsync(request, cancellationToken);
    }

    public async Task<FileContent?> DownloadAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await client.GetObjectAsync(
                _options.BucketName, key, cancellationToken);

            return new FileContent(
                response.ResponseStream,
                response.Headers.ContentType,
                response.ContentLength);
        }
        catch (AmazonS3Exception exception)
            when (exception.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task DeleteAsync(string key, CancellationToken cancellationToken = default)
    {
        await client.DeleteObjectAsync(_options.BucketName, key, cancellationToken);
    }
}
