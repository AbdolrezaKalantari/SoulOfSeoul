using Microsoft.AspNetCore.Mvc;
using SoulOfSeoul.Application.Common;
using SoulOfSeoul.Application.DTOs.Album;
using SoulOfSeoul.Application.Interfaces;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;

namespace SoulOfSeoul.WebApp.Controllers
{
    public class AlbumController(
    IAlbumService albumService,
    ITrackService trackService,
    IHttpClientFactory httpFactory,
    ILogger<AlbumController> logger) : BaseController
    {
        [HttpGet("albums")]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await albumService.GetPublishedAlbumsAsync(ct);
            return result.Succeeded ? View(result.Value) : View(new AlbumListPageDto());
        }

        [HttpGet("tracks/{id:guid}/download")]
        public async Task<IActionResult> DownloadTrack(Guid id, CancellationToken ct)
        {
            var result = await trackService.GetDownloadInfoAsync(id, ct);
            if (!result.Succeeded)
                return NotFound();

            var d = result.Value;

            var http = httpFactory.CreateClient();

            byte[] audio;
            try
            {
                audio = await http.GetByteArrayAsync(d.AudioUrl, ct);
            }
            catch (HttpRequestException ex)
            {
                logger.LogWarning(ex, "Audio fetch failed for {Id}", id);
                return NotFound();
            }

            var ext = Path.GetExtension(new Uri(d.AudioUrl).AbsolutePath).ToLowerInvariant();

            byte[]? cover = null;
            string? mime = null;

            if (!string.IsNullOrWhiteSpace(d.CoverUrl))
            {
                try
                {
                    var url = Uri.TryCreate(d.CoverUrl, UriKind.Absolute, out var u)
                        ? u
                        : new Uri(new Uri($"{Request.Scheme}://{Request.Host}"), d.CoverUrl);

                    var raw = await http.GetByteArrayAsync(url, ct);

                    // تبدیل هر فرمتی (از جمله WebP) به JPEG برای سازگاری با ویندوز
                    using var img = SixLabors.ImageSharp.Image.Load(raw);
                    if (img.Width > 600 || img.Height > 600)
                    {
                        img.Mutate(x => x.Resize(new ResizeOptions
                        {
                            Size = new Size(600, 600),
                            Mode = ResizeMode.Max
                        }));
                    }

                    using var ms = new MemoryStream();
                    img.Save(ms, new JpegEncoder { Quality = 90 });
                    cover = ms.ToArray();
                    mime = "image/jpeg";
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Cover fetch/convert failed for {Id}", id);
                    cover = null;
                    mime = null;
                }
            }

            try
            {
                audio = AudioTagWriter.Write(audio, ext, d, cover, mime);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Tag write failed for {Id}", id);
            }

            var invalid = Path.GetInvalidFileNameChars();
            var safe = new string($"{d.Artist} - {d.Title}".Where(c => !invalid.Contains(c)).ToArray()).Trim();
            var contentType = ext switch
            {
                ".m4a" => "audio/mp4",
                ".wav" => "audio/wav",
                _ => "audio/mpeg"
            };

            return File(audio, contentType, safe + ext);
        }



        [HttpGet("albums/{slug}")]
        public async Task<IActionResult> Details(string slug, CancellationToken ct)
        {
            var result = await albumService.GetAlbumDetailsAsync(slug, ct);
            if (!result.Succeeded)
                return NotFound();

            return View(result.Value);
        }


    }
}
