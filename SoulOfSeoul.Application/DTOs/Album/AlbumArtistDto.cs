using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoulOfSeoul.Application.DTOs.Album
{
    public class AlbumArtistDto
    {
        public Guid Id { get; init; }
        public string Slug { get; init; } = default!;
        public string Name { get; init; } = default!;
        public string? NameFa { get; init; }
        public string? ImagePath { get; init; }   // نام فیلد را با entity Artist هماهنگ کنید
    }
}
