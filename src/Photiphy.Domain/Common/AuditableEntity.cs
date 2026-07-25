namespace Photiphy.Domain.Common;

/// <summary>
/// Convenience base for entities that are both audited and archivable, so the
/// bookkeeping properties are declared once.
/// </summary>
public abstract class AuditableEntity : BaseEntity, IAuditable, IArchivable
{
    public DateTime CreatedAtUtc { get; set; }

    public Guid? CreatedByUserId { get; set; }

    public DateTime? ModifiedAtUtc { get; set; }

    public Guid? ModifiedByUserId { get; set; }

    public DateTime? ArchivedAtUtc { get; set; }

    public Guid? ArchivedByUserId { get; set; }

    public bool IsArchived => ArchivedAtUtc.HasValue;

    public void Archive(Guid? archivedByUserId = null)
    {
        if (IsArchived)
        {
            return;
        }

        ArchivedAtUtc = DateTime.UtcNow;
        ArchivedByUserId = archivedByUserId;
    }

    public void Restore()
    {
        ArchivedAtUtc = null;
        ArchivedByUserId = null;
    }
}
