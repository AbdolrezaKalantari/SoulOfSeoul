namespace SoulOfSeoul.Application.DTOs.Album
{
    public class AlbumTrackDto
    {
        public Guid Id { get; set; }
        public short Number { get; set; }
        public string Title { get; set; } = default!;
        public string? AudioUrl { get; set; }
        public string? Duration { get; set; }
        public string? Lyrics { get; set; } = string.Empty;
    }
}
