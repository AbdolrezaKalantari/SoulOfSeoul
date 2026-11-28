using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Application.DTOs.Album
{
    public class HomeAlbumDto
    {
        public Guid Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string TitleFa { get; set; } = string.Empty;
        public string CoverImagePath { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public AlbumType Type { get; set; }
        public string TypeTitle { get; set; } = string.Empty;
        public string ArtistSlug { get; set; } = string.Empty;
        public string ArtistName { get; set; } = string.Empty;
        public string ArtistNameFa { get; set; } = string.Empty;
    }
}
