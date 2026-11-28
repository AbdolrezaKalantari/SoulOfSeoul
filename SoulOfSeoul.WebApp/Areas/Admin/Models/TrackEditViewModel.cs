using Microsoft.AspNetCore.Mvc.Rendering;
using SoulOfSeoul.Application.DTOs.Track;

namespace SoulOfSeoul.WebApp.Areas.Admin.Models
{
    public sealed class TrackEditViewModel
    {
        public UpdateTrackDto Track { get; set; } = new();
        public IEnumerable<SelectListItem> Albums { get; set; } = [];
        public string? CurrentDuration { get; set; }
        public string? CurrentFileSize { get; set; }
    }
}
