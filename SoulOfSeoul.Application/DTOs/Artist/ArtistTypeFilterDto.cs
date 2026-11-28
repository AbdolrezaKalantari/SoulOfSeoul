using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Application.DTOs.Artist
{
    public sealed class ArtistTypeFilterDto
    {
        public ArtistType Value { get; init; }
        public string Title { get; init; } = default!;
    }

}
