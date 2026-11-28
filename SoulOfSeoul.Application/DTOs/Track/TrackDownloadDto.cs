using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoulOfSeoul.Application.DTOs.Track
{
    public sealed record TrackDownloadDto(
     string Title, string Artist, string Album, int Number,
     int Year, string AudioUrl, string? CoverUrl, string? Lyrics);

}
