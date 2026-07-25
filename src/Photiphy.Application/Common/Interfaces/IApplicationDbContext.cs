using Microsoft.EntityFrameworkCore;
using Photiphy.Domain.Entities;

namespace Photiphy.Application.Common.Interfaces;

/// <summary>
/// Abstraction over the persistence context so the Application layer can query
/// and save data without depending on the concrete EF Core / Infrastructure type.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<User> Users { get; }

    DbSet<Photo> Photos { get; }

    DbSet<Studio> Studios { get; }

    DbSet<Employee> Employees { get; }

    DbSet<Album> Albums { get; }

    DbSet<Media> Media { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
