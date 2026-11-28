using Microsoft.AspNetCore.Mvc.Rendering;
using SoulOfSeoul.Application.DTOs.Track;

namespace SoulOfSeoul.WebApp.Areas.Admin.Models
{
    public class TrackCreateViewModel
    {
        public AddTrackDto Track { get; set; } = new();
        public List<SelectListItem> Albums { get; set; } = [];
    }
}
