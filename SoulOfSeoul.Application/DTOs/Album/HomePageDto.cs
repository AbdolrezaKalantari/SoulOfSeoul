namespace SoulOfSeoul.Application.DTOs.Album
{
    public class HomePageDto
    {
        public IReadOnlyList<HomeAlbumDto> LatestAlbums { get; set; } = [];
        public IReadOnlyList<HomeAlbumDto> OstAlbums { get; set; } = [];
        public IReadOnlyList<HomeAlbumDto> RingtoneAlbums { get; set; } = [];
        public IReadOnlyList<HomeAlbumDto> KoreanAlbums { get; set; } = [];
        public IReadOnlyList<HomeAlbumDto> ChineseAlbums { get; set; } = [];
        public IReadOnlyList<HomeAlbumDto> JapaneseAlbums { get; set; } = [];
    }
}
