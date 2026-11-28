using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoulOfSeoul.Application.Common.Errors;
using SoulOfSeoul.Application.Common.Results;
using SoulOfSeoul.Application.DTOs.Album;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.WebApp.Areas.Admin.Models;

namespace SoulOfSeoul.WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOnly")]
    public class AlbumController(IAlbumService albumService, IArtistService artistService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await albumService.GetAllForAdminAsync(ct);

            if (!result.Succeeded)
            {
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "خطا در دریافت لیست آلبوم‌ها";
                return View(Array.Empty<AlbumListItemDto>());
            }

            return View(result.Value ?? Array.Empty<AlbumListItemDto>());
        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            var vm = new AlbumCreateViewModel();
            await FillArtistsAsync(vm, ct);
            return View(vm);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AlbumCreateViewModel vm, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await FillArtistsAsync(vm, ct);
                return View(vm);
            }

            var result = await albumService.AddAlbumAsync(vm.Album, ct);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                await FillArtistsAsync(vm, ct);
                return View(vm);
            }

            TempData["Success"] = "آلبوم با موفقیت ثبت شد";
            return RedirectToAction(nameof(Index), "album", new { area = "Admin" });
        }
        private async Task FillArtistsAsync(AlbumCreateViewModel vm, CancellationToken ct)
        {
            var result = await artistService.GetArtistOptionsAsync(ct);
            vm.Artists = (result.Value ?? [])
                .Select(a => new SelectListItem(a.Name, a.Id.ToString(), a.Id == vm.Album.ArtistId));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
        {
            var result = await albumService.GetForEditAsync(id, ct);
            if (!result.Succeeded)
            {
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "آلبوم یافت نشد";
                return RedirectToAction(nameof(Index));
            }

            var d = result.Value!;
            var vm = new AlbumEditViewModel
            {
                CurrentCoverPath = d.CoverImagePath,
                Album = new EditAlbumDto
                {
                    Id = d.Id,
                    Title = d.Title,
                    TitleFa = d.TitleFa,
                    Slug = d.Slug,
                    Description = d.Description,
                    ReleaseDate = d.ReleaseDate,
                    Type = d.Type,
                    IsPublished = d.IsPublished,
                    ArtistId = d.ArtistId
                }
            };
            await FillArtistsAsync(vm, ct);
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, AlbumEditViewModel vm, CancellationToken ct)
        {
            if (id != vm.Album.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await FillArtistsAsync(vm, ct);
                return View(vm);
            }

            var result = await albumService.UpdateAsync(vm.Album, ct);
            if (!result.Succeeded)
            {
                if (result.ErrorType == ErrorType.NotFound)
                {
                    TempData["Error"] = result.Errors.FirstOrDefault();
                    return RedirectToAction(nameof(Index));
                }

                foreach (var e in result.Errors)
                    ModelState.AddModelError(string.Empty, e);
                await FillArtistsAsync(vm, ct);
                return View(vm);
            }

            TempData["Success"] = "آلبوم با موفقیت ویرایش شد.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(Guid id, CancellationToken ct)
        {
            var result = await albumService.DeleteAsync(id, ct);
            if (result.Succeeded)
                TempData["Success"] = "آلبوم حذف شد.";
            else
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "خطا در حذف آلبوم";

            return RedirectToAction(nameof(Index));
        }

        private async Task FillArtistsAsync(AlbumEditViewModel vm, CancellationToken ct)
        {
            var r = await artistService.GetArtistOptionsAsync(ct);
            vm.Artists = r.Succeeded ? r.Value! : Array.Empty<ArtistOptionDto>();
            if (!r.Succeeded)
                ModelState.AddModelError(string.Empty, "خطا در دریافت لیست هنرمندان");
        }

    }
}
