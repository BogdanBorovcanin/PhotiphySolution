namespace Photiphy.Application.Common.Interfaces;

/// <summary>
/// A stored object's bytes plus the metadata needed to serve it back.
/// The caller owns <see cref="Stream"/> and must dispose it.
/// </summary>
public sealed record FileContent(Stream Stream, string ContentType, long Length);

/// <summary>
/// Object storage for binary content. Keeps the Application layer independent
/// of S3/SeaweedFS specifics — handlers only deal in keys and streams.
/// </summary>
public interface IFileStorage
{
    Task UploadAsync(
        string key,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default);

    /// <summary>Returns null when no object exists for <paramref name="key"/>.</summary>
    Task<FileContent?> DownloadAsync(string key, CancellationToken cancellationToken = default);

    Task DeleteAsync(string key, CancellationToken cancellationToken = default);
}
