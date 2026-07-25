using Photiphy.Domain.Common;
using Photiphy.Domain.Enums;

namespace Photiphy.Domain.Entities;

/// <summary>
/// A single image or video inside an <see cref="Album"/>. Only the pointer is
/// stored here; the bytes live in object storage under <see cref="StorageKey"/>.
/// </summary>
public class Media : AuditableEntity
{
    public Guid AlbumId { get; set; }

    public Album? Album { get; set; }

    /// <summary>Employee who uploaded the file, when it was a studio member.</summary>
    public Guid? UploadedByEmployeeId { get; set; }

    public Employee? UploadedByEmployee { get; set; }

    /// <summary>Original name as supplied by the uploader; never used as a key.</summary>
    public required string FileName { get; set; }

    /// <summary>Object storage key. Derived from ids, not from user input.</summary>
    public required string StorageKey { get; set; }

    public required string ContentType { get; set; }

    public long SizeInBytes { get; set; }

    public MediaKind Kind { get; set; } = MediaKind.Image;

    public int? WidthPixels { get; set; }

    public int? HeightPixels { get; set; }

    /// <summary>When the shot was taken, if the file carried that metadata.</summary>
    public DateTime? CapturedAtUtc { get; set; }
}
