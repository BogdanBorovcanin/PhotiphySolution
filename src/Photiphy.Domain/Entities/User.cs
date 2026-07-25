using Photiphy.Domain.Common;

namespace Photiphy.Domain.Entities;

public class User : BaseEntity
{
    public required string Email { get; set; }

    public required string FullName { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
