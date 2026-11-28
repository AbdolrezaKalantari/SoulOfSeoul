using SoulOfSeoul.Domain.Emuns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoulOfSeoul.Application.DTOs.Album
{
    public sealed class AlbumDetailsDto
    {
        public Guid Id { get; init; }
        public string Slug { get; init; } = default!;
        public string Title { get; init; } = default!;
        public string? TitleFa { get; init; }
        public string? Description { get; init; }
        public string? CoverImagePath { get; init; }
        public DateOnly ReleaseDate { get; init; }
        public int ReleaseYear { get; init; }
        public AlbumType Type { get; init; }
        public string TypeTitle { get; init; } = default!;

        public AlbumArtistDto Artist { get; init; } = default!;
        public IReadOnlyList<AlbumTrackDto> Tracks { get; init; } = [];

        public int TrackCount => Tracks.Count;
    }
}
