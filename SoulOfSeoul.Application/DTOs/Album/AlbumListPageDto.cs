namespace SoulOfSeoul.Application.DTOs.Album
{
    public class AlbumListPageDto
    {
        public IReadOnlyList<AlbumCardDto> Albums { get; set; } = Array.Empty<AlbumCardDto>();
        public IReadOnlyList<AlbumTypeFilterDto> Types { get; set; } = Array.Empty<AlbumTypeFilterDto>();
        public IReadOnlyList<int> Years { get; set; } = Array.Empty<int>();
    }
}
