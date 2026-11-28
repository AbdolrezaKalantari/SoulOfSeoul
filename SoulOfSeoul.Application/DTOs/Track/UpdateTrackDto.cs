using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Track
{
    public sealed class UpdateTrackDto
    {
        public Guid Id { get; set; }

        [Required, Display(Name = "آلبوم")]
        public Guid AlbumId { get; set; }

        [Required, StringLength(120)]
        public string Slug { get; set; } = default!;

        [Required, StringLength(200)]
        public string Title { get; set; } = default!;

        [Required, StringLength(200)]
        public string TitleFa { get; set; } = default!;

        public string? Lyrics { get; set; }

        [Range(1, 999)]
        public short TrackNumber { get; set; }

        public bool IsPublished { get; set; }

        public IFormFile? AudioFile { get; set; }
    }
}
