using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Photiphy.Domain.Entities;

namespace Photiphy.Infrastructure.Persistence.Configurations;

internal sealed class PhotoConfiguration : IEntityTypeConfiguration<Photo>
{
    public void Configure(EntityTypeBuilder<Photo> builder)
    {
        builder.ToTable("photos");

        builder.HasKey(photo => photo.Id);

        builder.Property(photo => photo.FileName)
            .HasMaxLength(260)
            .IsRequired();

        builder.Property(photo => photo.StorageKey)
            .HasMaxLength(512)
            .IsRequired();

        builder.HasIndex(photo => photo.StorageKey)
            .IsUnique();

        builder.Property(photo => photo.ContentType)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(photo => photo.SizeInBytes)
            .IsRequired();

        builder.Property(photo => photo.UploadedByUserId)
            .IsRequired();

        // Photos are always listed per owner, newest first.
        builder.HasIndex(photo => new { photo.UploadedByUserId, photo.UploadedAtUtc });
    }
}
