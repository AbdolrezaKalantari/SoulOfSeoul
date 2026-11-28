using Microsoft.AspNetCore.Mvc;
using SoulOfSeoul.Application.DTOs.Artist;
using SoulOfSeoul.Application.Interfaces;

namespace SoulOfSeoul.WebApp.Controllers
{
    public class ArtistController(IArtistService artistService, IAlbumService albumService) : BaseController
    {
        [HttpGet("artists")]
        public async Task<IActionResult> Index()
        {
            var result = await artistService.GetActiveArtistsAsync(Ct);
            return result.Succeeded ? View(result.Value) : View(new ArtistListPageDto());
        }
        [HttpGet("artists/{slug}")]
        public async Task<IActionResult> Details(string slug, CancellationToken cancellationToken)
        {
            var result = await artistService.GetDetailsBySlugAsync(slug, cancellationToken);

            if (!result.Succeeded)
                return NotFound();

            return View(result.Value);
        }

        [HttpGet("artists/{artistId:guid}/albums")]
        [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Any)]
        public async Task<IActionResult> Albums(Guid artistId, CancellationToken cancellationToken)
        {
            var result = await albumService.GetAlbumsByArtistIdAsync(artistId, cancellationToken);

            if (!result.Succeeded || result.Value.Count == 0)
                return Content(string.Empty, "text/html");

            return PartialView("_ArtistAlbums", result.Value);
        }
    }
}
