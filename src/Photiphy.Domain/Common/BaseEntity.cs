namespace Photiphy.Domain.Common;

/// <summary>
/// Base type for all persisted domain entities.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
}
