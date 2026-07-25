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

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
