namespace Photiphy.Domain.Common;

/// <summary>
/// Entities that record who created and last changed them. The values are
/// stamped centrally when changes are saved, never by hand in a handler.
/// </summary>
public interface IAuditable
{
    DateTime CreatedAtUtc { get; set; }

    Guid? CreatedByUserId { get; set; }

    DateTime? ModifiedAtUtc { get; set; }

    Guid? ModifiedByUserId { get; set; }
}
