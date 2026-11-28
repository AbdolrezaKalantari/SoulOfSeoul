using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SoulOfSeoul.Domain.Entities;
using System.Reflection.Emit;

namespace SoulOfSeoul.Infrastructure.Configuration
{
    public class TrackConfiguration : IEntityTypeConfiguration<Track>
    {
        public void Configure(EntityTypeBuilder<Track> b)
        {
            b.ToTable("Tracks");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEWSEQUENTIALID()");


            b.Property(x => x.Slug).HasMaxLength(150).IsUnicode(false).IsRequired();
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.TitleFa).HasMaxLength(200).IsRequired();
            b.Property(x => x.Lyrics).HasColumnType("nvarchar(max)");
            b.Property(x => x.AudioFilePath).HasMaxLength(300).IsUnicode(false).IsRequired();
            b.Property(x => x.AudioDuration).HasColumnType("int")
                .HasConversion(v => v.HasValue ? (int?)Math.Round(v.Value.TotalSeconds) : null, v => v.HasValue ? TimeSpan.FromSeconds(v.Value) : null);

            b.Property(x => x.TrackNumber).HasColumnType("smallint");
            b.Property(x => x.CreatedAt).HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            b.HasIndex(x => x.Slug).IsUnique();
            b.HasIndex(x => new { x.AlbumId, x.TrackNumber })
                .IsUnique()
                .IncludeProperties(x => new
                {
                    x.Title,
                    x.TitleFa,
                    x.Slug,
                    x.AudioDuration,
                    x.IsPublished,
                    x.PlayCount
                });

            b.HasOne(x => x.Album)
         .WithMany(a => a.Tracks)
        .HasForeignKey(x => x.AlbumId)
        .OnDelete(DeleteBehavior.Cascade);


            // محبوب‌ترین آهنگ‌ها
            b.HasIndex(x => x.PlayCount)
                .IsDescending()
                .HasFilter("[IsPublished] = 1");

            // جدیدترین آهنگ‌ها
            b.HasIndex(x => x.CreatedAt)
                .IsDescending()
                .HasFilter("[IsPublished] = 1");
        }
    }
}
