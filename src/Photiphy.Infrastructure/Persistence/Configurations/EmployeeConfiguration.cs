using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Photiphy.Domain.Entities;

namespace Photiphy.Infrastructure.Persistence.Configurations;

internal sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("employees");

        builder.HasKey(employee => employee.Id);

        builder.Property(employee => employee.FullName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(employee => employee.Email)
            .HasMaxLength(256)
            .IsRequired();

        // Stored as text so the column stays readable and reordering the enum
        // cannot silently change the meaning of existing rows.
        builder.Property(employee => employee.Role)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(employee => employee.UserId)
            .IsRequired();

        builder.HasIndex(employee => employee.UserId);

        // A person holds at most one post per studio.
        builder.HasIndex(employee => new { employee.StudioId, employee.UserId })
            .IsUnique();

        builder.HasOne(employee => employee.Studio)
            .WithMany(studio => studio.Employees)
            .HasForeignKey(employee => employee.StudioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(employee => employee.ArchivedAtUtc == null);
    }
}
