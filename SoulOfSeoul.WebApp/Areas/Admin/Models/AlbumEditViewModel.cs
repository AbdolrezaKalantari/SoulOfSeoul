using SoulOfSeoul.Application.DTOs.Album;

namespace SoulOfSeoul.WebApp.Areas.Admin.Models
{
    public class AlbumEditViewModel
    {
        public EditAlbumDto Album { get; set; } = new();
        public string? CurrentCoverPath { get; set; }
        public IReadOnlyList<ArtistOptionDto> Artists { get; set; } = Array.Empty<ArtistOptionDto>();
    }
}
