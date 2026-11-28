using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Infrastructure.Configuration
{
    public class StoryConfiguration : IEntityTypeConfiguration<Story>
    {
        public void Configure(EntityTypeBuilder<Story> b)
        {
            b.ToTable("Stories");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEWSEQUENTIALID()");


            b.Property(x => x.Title).HasMaxLength(100).IsRequired();
            b.Property(x => x.Description).HasMaxLength(500);
            b.Property(x => x.CoverUrl).HasMaxLength(300).IsUnicode(false).IsRequired();
            b.Property(x => x.ContentUrl).HasMaxLength(300).IsUnicode(false).IsRequired();
            b.Property(x => x.CreatedAt).HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            b.Property(x => x.ExpiresAt).HasColumnType("datetime2(0)");

            b.HasIndex(x => x.ExpiresAt).HasFilter("[IsActive] = 1").IncludeProperties(x => new { x.Title, x.CoverUrl, x.ContentUrl, x.IsVideo, x.CreatedAt });
            b.HasIndex(s => s.ExpiresAt);
            b.HasIndex(s => new { s.IsActive, s.ExpiresAt });
        }
    }
}
