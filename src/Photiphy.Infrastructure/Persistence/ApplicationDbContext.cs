using Microsoft.EntityFrameworkCore;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Domain.Entities;

namespace Photiphy.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Photo> Photos => Set<Photo>();

    public DbSet<Studio> Studios => Set<Studio>();

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Album> Albums => Set<Album>();

    public DbSet<Media> Media => Set<Media>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
