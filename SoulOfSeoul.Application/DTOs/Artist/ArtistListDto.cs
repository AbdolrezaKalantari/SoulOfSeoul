namespace SoulOfSeoul.Application.DTOs.Artist
{
    public class ArtistListDto
    {
        public List<ArtistListItemDto> Items { get; init; } = [];
        public int TotalCount { get; init; }
        public int Page { get; init; }
        public int PageSize { get; init; }
        public int TotalPages { get; init; }
        public bool HasPrevious => Page > 1;
        public bool HasNext => Page < TotalPages;
    }
}
