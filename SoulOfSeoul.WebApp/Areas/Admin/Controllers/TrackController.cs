using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoulOfSeoul.Application.DTOs.Track;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.WebApp.Areas.Admin.Models;

namespace SoulOfSeoul.WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOnly")]
    public class TrackController(ITrackService trackService) : Controller
    {
        private const int MaxRequestBytes = 55 * 1024 * 1024;

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await trackService.GetAllAsync(ct);
            var tracks = result.Succeeded ? result.Value : new List<TrackListItemDto>();
            return View(tracks);
        }
        [HttpGet]
        public async Task<IActionResult> Create(Guid? albumId, CancellationToken ct)
        {
            var vm = new TrackCreateViewModel();
            vm.Track.AlbumId = albumId ?? Guid.Empty;
            await FillAlbumsAsync(vm, ct);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxRequestBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestBytes)]
        public async Task<IActionResult> Create(TrackCreateViewModel vm, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await FillAlbumsAsync(vm, ct);
                return View(vm);
            }

            var result = await trackService.AddTrackAsync(vm.Track, ct);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Errors[0]);
                await FillAlbumsAsync(vm, ct);
                return View(vm);
            }

            TempData["Success"] = "ترک با موفقیت ثبت شد";
            return RedirectToAction(nameof(Index));
        }

        private async Task FillAlbumsAsync(TrackCreateViewModel vm, CancellationToken ct)
        {
            var result = await trackService.GetAlbumOptionsAsync(ct);
            vm.Albums = (result.Succeeded ? result.Value : new List<AlbumOptionDto>())
                .Select(a => new SelectListItem(a.Title, a.Id.ToString(), a.Id == vm.Track.AlbumId))
                .ToList();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var result = await trackService.DeleteTrackAsync(id, ct);

            if (result.Succeeded)
                TempData["Success"] = "ترک با موفقیت حذف شد";
            else
                TempData["Error"] = result.Errors;

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
        {
            var result = await trackService.GetForEditAsync(id, ct);
            if (!result.Succeeded)
            {
                TempData["Error"] = result.Errors;
                return RedirectToAction(nameof(Index));
            }

            var options = await trackService.GetAlbumOptionsAsync(ct);
            var albums = options.Succeeded ? options.Value : new List<AlbumOptionDto>();

            return View(new TrackEditViewModel
            {
                Track = result.Value,
                Albums = albums.Select(a => new SelectListItem(a.Title, a.Id.ToString(), a.Id == result.Value.AlbumId))
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(52_428_800)]
        public async Task<IActionResult> Edit(TrackEditViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                var invalidOptions = await trackService.GetAlbumOptionsAsync(ct);
                var invalidAlbums = invalidOptions.Succeeded ? invalidOptions.Value : new List<AlbumOptionDto>();
                model.Albums = invalidAlbums.Select(a => new SelectListItem(a.Title, a.Id.ToString(), a.Id == model.Track.AlbumId));
                return View(model);
            }

            var result = await trackService.UpdateTrackAsync(model.Track, ct);

            if (result.Succeeded)
            {
                TempData["Success"] = "ترک با موفقیت ویرایش شد";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result.Errors[0]!);
            var options = await trackService.GetAlbumOptionsAsync(ct);
            var albums = options.Succeeded ? options.Value : new List<AlbumOptionDto>();
            model.Albums = albums.Select(a => new SelectListItem(a.Title, a.Id.ToString(), a.Id == model.Track.AlbumId));
            return View(model);
        }


    }
}
