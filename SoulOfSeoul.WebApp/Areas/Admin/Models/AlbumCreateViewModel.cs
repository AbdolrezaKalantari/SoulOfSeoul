using Microsoft.AspNetCore.Mvc.Rendering;
using SoulOfSeoul.Application.DTOs.Album;

namespace SoulOfSeoul.WebApp.Areas.Admin.Models
{
    public class AlbumCreateViewModel
    {
        public AddAlbumDto Album { get; set; } = new() { ReleaseDate = DateOnly.FromDateTime(DateTime.Today) };
        public IEnumerable<SelectListItem> Artists { get; set; } = [];
    }
}
