using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Photiphy.Domain.Entities;

namespace Photiphy.Infrastructure.Persistence.Configurations;

internal sealed class StudioConfiguration : IEntityTypeConfiguration<Studio>
{
    public void Configure(EntityTypeBuilder<Studio> builder)
    {
        builder.ToTable("studios");

        builder.HasKey(studio => studio.Id);

        builder.Property(studio => studio.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(studio => studio.Slug)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasIndex(studio => studio.Slug)
            .IsUnique();

        builder.Property(studio => studio.Description)
            .HasMaxLength(2000);

        builder.Property(studio => studio.ContactEmail)
            .HasMaxLength(256);

        // Archived studios stay in the table but drop out of queries.
        builder.HasQueryFilter(studio => studio.ArchivedAtUtc == null);
    }
}
