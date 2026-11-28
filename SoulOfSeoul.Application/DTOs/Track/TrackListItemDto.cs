namespace SoulOfSeoul.Application.DTOs.Track
{
    public class TrackListItemDto
    {
        public Guid Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string TitleFa { get; set; } = string.Empty;
        public short TrackNumber { get; set; }
        public string? Duration { get; set; }
        public string FileSize { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
        public long PlayCount { get; set; }
        public Guid AlbumId { get; set; }
        public string AlbumTitle { get; set; } = string.Empty;
    }

}
