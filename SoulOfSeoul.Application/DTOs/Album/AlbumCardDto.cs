using SoulOfSeoul.Domain.Emuns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoulOfSeoul.Application.DTOs.Album
{
    public class AlbumCardDto
    {
        public Guid Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? TitleFa { get; set; }
        public string? CoverImagePath { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public int ReleaseYear { get; set; }
        public AlbumType Type { get; set; }
        public string TypeTitle { get; set; } = string.Empty;
        public Guid ArtistId { get; set; }
        public string ArtistSlug { get; set; } = string.Empty;
        public string ArtistName { get; set; } = string.Empty;
        public string? ArtistNameFa { get; set; }
    }
}
