using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Infrastructure.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> b)
        {
            b.ToTable("Users");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEWSEQUENTIALID()");

            b.Property(x => x.Name).HasMaxLength(50).IsRequired();
            b.Property(x => x.LastName).HasMaxLength(50).IsRequired();

            b.Property(x => x.Username).HasMaxLength(32).IsRequired();
            b.Property(x => x.Email).HasMaxLength(254).IsRequired();
            b.Property(x => x.PhoneNumber).HasMaxLength(15).IsUnicode(false).IsRequired();

            b.Property(x => x.HashPassword).HasMaxLength(256).IsUnicode(false).IsRequired();

            b.Property(x => x.BirthDate).HasColumnType("date");
            b.Property(x => x.Gender).HasConversion<byte>();
            b.Property(x => x.Role).HasConversion<byte>();
            b.Property(x => x.AccountType).HasConversion<byte>();

            b.Property(x => x.CreatedAt).HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            b.Property(x => x.PasswordResetToken).HasMaxLength(64).IsUnicode(false);
            b.Property(x => x.PasswordResetTokenExpiresAt).HasColumnType("datetime2(0)");
            b.Property(x => x.EmailVerificationToken).HasMaxLength(64).IsUnicode(false);
            b.Property(x => x.EmailVerificationTokenExpiresAt).HasColumnType("datetime2(0)");

            b.HasIndex(x => x.Username).IsUnique();
            b.HasIndex(x => x.Email).IsUnique();
            b.HasIndex(x => x.PhoneNumber).IsUnique()
                .HasFilter("[PhoneNumber] <> ''");

            b.HasIndex(x => x.PasswordResetToken)
                .HasFilter("[PasswordResetToken] IS NOT NULL");
            b.HasIndex(x => x.EmailVerificationToken)
                .HasFilter("[EmailVerificationToken] IS NOT NULL");

            b.HasMany(x => x.Tokens)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(u => u.CreatedAt);

        }
    }
}
