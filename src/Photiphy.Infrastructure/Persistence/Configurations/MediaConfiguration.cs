using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Photiphy.Domain.Entities;

namespace Photiphy.Infrastructure.Persistence.Configurations;

internal sealed class MediaConfiguration : IEntityTypeConfiguration<Media>
{
    public void Configure(EntityTypeBuilder<Media> builder)
    {
        builder.ToTable("media");

        builder.HasKey(media => media.Id);

        builder.Property(media => media.FileName)
            .HasMaxLength(260)
            .IsRequired();

        builder.Property(media => media.StorageKey)
            .HasMaxLength(512)
            .IsRequired();

        builder.HasIndex(media => media.StorageKey)
            .IsUnique();

        builder.Property(media => media.ContentType)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(media => media.Kind)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.HasOne(media => media.Album)
            .WithMany(album => album.Media)
            .HasForeignKey(media => media.AlbumId)
            .OnDelete(DeleteBehavior.Cascade);

        // Keep the media row if the uploader's employee record goes away.
        builder.HasOne(media => media.UploadedByEmployee)
            .WithMany(employee => employee.UploadedMedia)
            .HasForeignKey(media => media.UploadedByEmployeeId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(media => new { media.AlbumId, media.CapturedAtUtc });

        builder.HasQueryFilter(media => media.ArchivedAtUtc == null);
    }
}
