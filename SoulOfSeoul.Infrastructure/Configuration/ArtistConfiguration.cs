using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Infrastructure.Configuration
{
    public class ArtistConfiguration : IEntityTypeConfiguration<Artist>
    {
        public void Configure(EntityTypeBuilder<Artist> b)
        {
            b.ToTable("Artists");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEWSEQUENTIALID()");
            b.Property(x => x.Slug).HasMaxLength(100).IsUnicode(false).IsRequired();
            b.Property(x => x.Name).HasMaxLength(100).IsRequired();
            b.Property(x => x.NativeName).HasMaxLength(100).IsRequired();
            b.Property(x => x.NameFa).HasMaxLength(100).IsRequired();
            b.Property(x => x.Bio).HasMaxLength(4000);
            b.Property(x => x.ProfileImagePath).HasMaxLength(300).IsUnicode(false);
            b.Property(x => x.CoverImagePath).HasMaxLength(300).IsUnicode(false);
            b.Property(x => x.Country).HasMaxLength(60).IsUnicode(true);

            b.Property(x => x.InstagramUrl).HasMaxLength(300).IsUnicode(false);
            b.Property(x => x.Youtube).HasMaxLength(300).IsUnicode(false);
            b.Property(x => x.CompanyName).HasMaxLength(100);
            b.Property(x => x.Spotify).HasMaxLength(300).IsUnicode(false);

            b.Property(x => x.ArtistType).HasConversion<byte>();
            b.Property(x => x.CreatedAt).HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            b.HasIndex(x => x.Slug).IsUnique();

            b.HasIndex(x => x.Name).HasFilter("[IsActive] = 1");
            b.HasIndex(x => x.NameFa).HasFilter("[IsActive] = 1");
            b.HasIndex(x => x.FollowersCount).HasFilter("[IsActive] = 1");

            b.Property(x => x.FollowersCount).IsRequired().HasDefaultValue(0);

            b.ToTable("Artists", t =>
            {
                t.HasCheckConstraint("CK_Artists_Follower_NonNegative", "[FollowersCount] >= 0");
            });

            b.Property(x => x.Debut).HasColumnType("date").IsRequired(false);

            b.HasMany(x => x.Albums)
                .WithOne(x => x.Artist)
                .HasForeignKey(x => x.ArtistId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
