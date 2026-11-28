using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Domain.Entities
{
    public class Contact
    {
        public Guid Id { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public ContactMessageSubject Subject { get; set; }
        public string TextMessage { get; set; } = string.Empty;
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public ContactMessageStatus Status { get; set; } = ContactMessageStatus.New;
        public string AdminReply { get; set; } = string.Empty;
        public DateTime? ReplyAt { get; set; }
    }
}
