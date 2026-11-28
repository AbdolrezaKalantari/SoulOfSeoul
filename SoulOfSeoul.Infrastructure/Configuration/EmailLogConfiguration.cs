using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Infrastructure.Configuration
{
    public class EmailLogConfiguration : IEntityTypeConfiguration<EmailLog>
    {
        public void Configure(EntityTypeBuilder<EmailLog> b)
        {
            b.ToTable("EmailLogs");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEWSEQUENTIALID()");


            b.Property(x => x.Receiver).HasMaxLength(254).IsUnicode(false).IsRequired();
            b.Property(x => x.Subject).HasMaxLength(200).IsRequired();
            b.Property(x => x.Body).HasColumnType("nvarchar(max)").IsRequired();
            b.Property(x => x.ErrorMessage).HasMaxLength(1000);
            b.Property(x => x.SentAttempts).HasColumnType("tinyint");
            b.Property(x => x.Status).HasConversion<byte>();

            b.Property(x => x.CreatedAt).HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            b.Property(x => x.SentAt).HasColumnType("datetime2(0)");

            b.HasIndex(x => new { x.Status, x.CreatedAt })
                .HasFilter("[Status] IN (0, 2)");

            b.HasIndex(x => x.CreatedAt);
        }
    }
}
