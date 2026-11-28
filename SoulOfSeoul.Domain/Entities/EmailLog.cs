using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Domain.Entities
{
    public class EmailLog
    {
        public Guid Id { get; set; }
        public string Receiver { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public int SentAttempts { get; set; }
        public string? ErrorMessage { get; set; }
        public EmailStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? SentAt { get; set; }
    }

}
