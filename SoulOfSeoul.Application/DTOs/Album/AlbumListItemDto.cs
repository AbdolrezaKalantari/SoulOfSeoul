using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Application.DTOs.Album
{
    public class AlbumListItemDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? TitleFa { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string? CoverImagePath { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public AlbumType Type { get; set; }
        public bool IsPublished { get; set; }
        public Guid ArtistId { get; set; }
        public string ArtistName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
