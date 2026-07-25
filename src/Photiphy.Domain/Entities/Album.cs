using Photiphy.Domain.Common;

namespace Photiphy.Domain.Entities;

/// <summary>
/// A named set of media produced for a shoot, owned by a studio.
/// </summary>
public class Album : AuditableEntity
{
    public Guid StudioId { get; set; }

    public Studio? Studio { get; set; }

    public required string Title { get; set; }

    public string? Description { get; set; }

    /// <summary>Client the shoot was for; free text until clients are modelled.</summary>
    public string? ClientName { get; set; }

    public DateOnly? ShotOn { get; set; }

    public ICollection<Media> Media { get; set; } = [];
}
