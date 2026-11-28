using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Infrastructure.Configuration
{
    public class AlbumConfiguration : IEntityTypeConfiguration<Album>
    {
        public void Configure(EntityTypeBuilder<Album> b)
        {
            b.ToTable("Albums");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEWSEQUENTIALID()");

            b.Property(x => x.Slug).HasMaxLength(150).IsUnicode(false).IsRequired();
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.TitleFa).HasMaxLength(200).IsRequired();
            b.Property(x => x.Description).HasMaxLength(2000);
            b.Property(x => x.CoverImagePath).HasMaxLength(300).IsUnicode(false);

            b.Property(x => x.ReleaseDate).HasColumnType("date");
            b.Property(x => x.Type).HasConversion<byte>();
            b.Property(x => x.CreatedAt).HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            b.HasIndex(x => x.Slug).IsUnique();

            b.HasIndex(x => new { x.ArtistId, x.ReleaseDate })
                .IsDescending(false, true)
                .HasFilter("[IsPublished] = 1")
                .IncludeProperties(x => new { x.Title, x.TitleFa, x.Slug, x.CoverImagePath, x.Type });

            b.HasIndex(x => x.ReleaseDate)
                .IsDescending()
                .HasFilter("[IsPublished] = 1");

            b.HasMany(x => x.Tracks)
                .WithOne(x => x.Album)
                .HasForeignKey(x => x.AlbumId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => new { x.Type, x.ReleaseDate })
            .IsDescending(false, true)
            .HasFilter("[IsPublished] = 1");

        }
    }
}
