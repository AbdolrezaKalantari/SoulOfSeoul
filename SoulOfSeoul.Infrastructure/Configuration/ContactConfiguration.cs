using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Infrastructure.Configuration
{
    public class ContactConfiguration : IEntityTypeConfiguration<Contact>
    {
        public void Configure(EntityTypeBuilder<Contact> b)
        {
            b.ToTable("Contacts");

            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEWSEQUENTIALID()");


            b.Property(x => x.SenderName).HasMaxLength(100).IsRequired();
            b.Property(x => x.SenderEmail).HasMaxLength(254).IsUnicode(false).IsRequired();
            b.Property(x => x.TextMessage).HasMaxLength(4000).IsRequired();
            b.Property(x => x.AdminReply).HasMaxLength(4000);

            b.Property(x => x.Subject).HasConversion<byte>();
            b.Property(x => x.Status).HasConversion<byte>();

            b.Property(x => x.CreateAt).HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            b.Property(x => x.ReplyAt).HasColumnType("datetime2(0)");

            b.HasIndex(x => new { x.Status, x.CreateAt })
                .IsDescending(false, true);
            b.HasIndex(c => c.Status);
            b.HasIndex(c => c.CreateAt);

        }
    }
}
