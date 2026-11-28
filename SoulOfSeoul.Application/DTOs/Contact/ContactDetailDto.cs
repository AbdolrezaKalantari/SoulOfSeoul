using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Application.DTOs.Contact
{
    public sealed record ContactDetailDto(
     Guid Id,
     string SenderName,
     string SenderEmail,
     ContactMessageSubject Subject,
     string TextMessage,
     DateTime CreateAt,
     ContactMessageStatus Status,
     string? AdminReply,
     DateTime? ReplyAt);
}
