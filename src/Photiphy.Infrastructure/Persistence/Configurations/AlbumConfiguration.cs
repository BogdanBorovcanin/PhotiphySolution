using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Photiphy.Domain.Entities;

namespace Photiphy.Infrastructure.Persistence.Configurations;

internal sealed class AlbumConfiguration : IEntityTypeConfiguration<Album>
{
    public void Configure(EntityTypeBuilder<Album> builder)
    {
        builder.ToTable("albums");

        builder.HasKey(album => album.Id);

        builder.Property(album => album.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(album => album.Description)
            .HasMaxLength(2000);

        builder.Property(album => album.ClientName)
            .HasMaxLength(200);

        builder.HasOne(album => album.Studio)
            .WithMany(studio => studio.Albums)
            .HasForeignKey(album => album.StudioId)
            .OnDelete(DeleteBehavior.Restrict);

        // Albums are browsed per studio, most recent shoot first.
        builder.HasIndex(album => new { album.StudioId, album.ShotOn });

        builder.HasQueryFilter(album => album.ArchivedAtUtc == null);
    }
}
