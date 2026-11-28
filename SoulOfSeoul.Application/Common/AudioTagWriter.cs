using SoulOfSeoul.Application.DTOs.Track;
using TagLib;

namespace SoulOfSeoul.Application.Common
{
    public static class AudioTagWriter
    {
        public static byte[] Write(byte[] audio, string ext, TrackDownloadDto d, byte[]? cover, string? coverMime)
        {
            using var ms = new MemoryStream();
            ms.Write(audio);
            ms.Position = 0;

            using (var f = TagLib.File.Create(new MemAbstraction($"track{ext}", ms)))
            {
                f.Tag.Title = d.Title;
                f.Tag.Performers = [d.Artist];
                f.Tag.AlbumArtists = [d.Artist];
                f.Tag.Album = d.Album;
                f.Tag.Track = (uint)d.Number;
                f.Tag.Year = (uint)d.Year;
                if (!string.IsNullOrWhiteSpace(d.Lyrics)) f.Tag.Lyrics = d.Lyrics;
                if (cover is { Length: > 0 })
                    f.Tag.Pictures = [new Picture(new ByteVector(cover))
                    { Type = PictureType.FrontCover, MimeType = coverMime ?? "image/jpeg" }];
                f.Save();
            }
            return ms.ToArray();
        }

        private sealed class MemAbstraction(string name, MemoryStream ms) : TagLib.File.IFileAbstraction
        {
            public string Name => name;
            public Stream ReadStream => ms;
            public Stream WriteStream => ms;
            public void CloseStream(Stream s) => s.Position = 0;
        }
    }
}
