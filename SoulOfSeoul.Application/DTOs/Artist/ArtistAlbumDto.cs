using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Application.DTOs.Artist
{
    public class ArtistAlbumDto
    {
        public Guid Id { get; init; }
        public string Slug { get; init; } = default!;
        public string Title { get; init; } = default!;
        public string? TitleFa { get; init; }
        public string? CoverImagePath { get; init; }
        public int ReleaseYear { get; init; }
        public AlbumType Type { get; init; }
        public string TypeTitle { get; init; } = default!;
    }
}
