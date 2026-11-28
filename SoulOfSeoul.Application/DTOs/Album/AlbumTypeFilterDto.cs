using SoulOfSeoul.Domain.Emuns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoulOfSeoul.Application.DTOs.Album
{
    public class AlbumTypeFilterDto
    {
        public AlbumType Value { get; set; }
        public string Title { get; set; } = string.Empty;
    }
}
