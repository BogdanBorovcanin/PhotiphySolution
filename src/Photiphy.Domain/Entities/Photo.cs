using Photiphy.Domain.Common;

namespace Photiphy.Domain.Entities;

/// <summary>
/// Metadata for an uploaded photo. The bytes themselves live in object storage
/// under <see cref="StorageKey"/>; only the pointer is kept in the database.
/// </summary>
public class Photo : BaseEntity
{
    public required string FileName { get; set; }

    public required string StorageKey { get; set; }

    public required string ContentType { get; set; }

    public long SizeInBytes { get; set; }

    public Guid UploadedByUserId { get; set; }

    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
}
