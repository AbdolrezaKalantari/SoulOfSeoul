namespace SoulOfSeoul.Application.DTOs.Artist
{
    public sealed class ArtistListPageDto
    {
        public IReadOnlyList<ArtistCardDto> Artists { get; init; } = [];
        public IReadOnlyList<ArtistTypeFilterDto> Types { get; init; } = [];
        public IReadOnlyList<string> Countries { get; init; } = [];
        public int TotalCount => Artists.Count;
    }
}
