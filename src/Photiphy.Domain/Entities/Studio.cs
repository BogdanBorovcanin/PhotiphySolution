using Photiphy.Domain.Common;

namespace Photiphy.Domain.Entities;

/// <summary>
/// A photography studio: the organisation that employs people and owns albums.
/// </summary>
public class Studio : AuditableEntity
{
    public required string Name { get; set; }

    /// <summary>URL-friendly unique identifier, e.g. "north-light-studio".</summary>
    public required string Slug { get; set; }

    public string? Description { get; set; }

    public string? ContactEmail { get; set; }

    public ICollection<Employee> Employees { get; set; } = [];

    public ICollection<Album> Albums { get; set; } = [];
}
