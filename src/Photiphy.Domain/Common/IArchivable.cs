namespace Photiphy.Domain.Common;

/// <summary>
/// Entities that are archived rather than deleted. Archived rows stay in the
/// database and are filtered out of queries by default, so history and
/// references to them survive.
/// </summary>
public interface IArchivable
{
    DateTime? ArchivedAtUtc { get; set; }

    Guid? ArchivedByUserId { get; set; }

    /// <summary>
    /// Declared as a default interface member so it is not mapped as a column;
    /// the archived state is derived entirely from <see cref="ArchivedAtUtc"/>.
    /// </summary>
    bool IsArchived => ArchivedAtUtc.HasValue;
}
