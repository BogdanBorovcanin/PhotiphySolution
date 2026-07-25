using Photiphy.Domain.Common;
using Photiphy.Domain.Enums;

namespace Photiphy.Domain.Entities;

/// <summary>
/// A person working at a <see cref="Studio"/>. <see cref="UserId"/> ties the
/// employee to the identity provider's subject, so an authenticated caller can
/// be resolved to their studio membership.
/// </summary>
public class Employee : AuditableEntity
{
    public Guid StudioId { get; set; }

    public Studio? Studio { get; set; }

    /// <summary>Identity provider subject ("sub") for this person.</summary>
    public Guid UserId { get; set; }

    public required string FullName { get; set; }

    public required string Email { get; set; }

    public EmployeeRole Role { get; set; } = EmployeeRole.Photographer;

    public DateOnly? HiredOn { get; set; }

    public ICollection<Media> UploadedMedia { get; set; } = [];
}
