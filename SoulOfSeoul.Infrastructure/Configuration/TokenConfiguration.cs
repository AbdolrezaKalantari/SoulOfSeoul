using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Infrastructure.Configuration
{
    public class TokenConfiguration : IEntityTypeConfiguration<Token>
    {
        public void Configure(EntityTypeBuilder<Token> b)
        {
            b.ToTable("Tokens");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEWSEQUENTIALID()");


            b.Property(x => x.RefreshTokenHash)
                .HasColumnType("char(64)").IsRequired();

            b.Property(x => x.CreatedAt).HasColumnType("datetimeoffset(0)");
            b.Property(x => x.ExpiresAt).HasColumnType("datetimeoffset(0)");

            b.HasIndex(x => x.RefreshTokenHash).IsUnique();

            b.HasIndex(x => new { x.UserId, x.ExpiresAt })
                .HasFilter("[IsActive] = 1");

            b.HasIndex(x => x.ExpiresAt);
        }
    }
}



