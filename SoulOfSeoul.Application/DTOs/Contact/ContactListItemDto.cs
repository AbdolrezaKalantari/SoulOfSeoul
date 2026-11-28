using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Application.DTOs.Contact
{
    public sealed record ContactListItemDto(
     Guid Id,
     string SenderName,
     string SenderEmail,
     ContactMessageSubject Subject,
     string Preview,          // خلاصه متن، برای لیست
     DateTime CreateAt,
     ContactMessageStatus Status);
}
