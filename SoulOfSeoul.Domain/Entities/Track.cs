namespace SoulOfSeoul.Domain.Entities
{
    public class Track
    {
        public Guid Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string TitleFa { get; set; } = string.Empty;
        public string? Lyrics { get; set; }
        public string AudioFilePath { get; set; } = string.Empty;
        public TimeSpan? AudioDuration { get; set; }
        public long FileSizeBytes { get; set; }
        public int TrackNumber { get; set; }
        public long PlayCount { get; set; } = 0;
        public bool IsPublished { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid AlbumId { get; set; }
        public virtual Album Album { get; set; } = null!;
    }
}
