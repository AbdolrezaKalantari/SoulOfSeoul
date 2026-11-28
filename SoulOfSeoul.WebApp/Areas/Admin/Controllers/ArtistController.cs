using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoulOfSeoul.Application.Common.Errors;
using SoulOfSeoul.Application.Common.Results;
using SoulOfSeoul.Application.DTOs.Artist;
using SoulOfSeoul.Application.Interfaces;

namespace SoulOfSeoul.WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOnly")]
    public class ArtistController(IArtistService artistService) : Controller
    {
        #region Index Action
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int pageSize = 20, CancellationToken ct = default)
        {
            var result = await artistService.GetArtistsAsync(page, pageSize, ct);

            if (TempData["Success"] is string successMessage)
                ViewData["Success"] = successMessage;

            if (TempData["Warning"] is string warningMessage)
                ViewData["Warning"] = warningMessage;

            if (!result.Succeeded)
            {
                ViewData["Error"] = result.Errors.FirstOrDefault();
                return View(new ArtistListDto());
            }

            return View(result.Value);
        }
        #endregion

        #region Edit Actions
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id, CancellationToken ct = default)
        {
            var result = await artistService.GetArtistForEditAsync(id, ct);

            if (!result.Succeeded)
            {
                TempData["Error"] = result.Errors.FirstOrDefault();
                return RedirectToAction(nameof(Index), "Artist", new { area = "Admin" });
            }

            var e = result.Value!;
            var model = new UpdateArtistDto
            {
                Id = e.Id,
                Name = e.Name,
                NativeName = e.NativeName,
                NameFa = e.NameFa,
                Slug = e.Slug,
                Bio = e.Bio,
                ArtistType = e.ArtistType,
                Country = e.Country,
                CompanyName = e.CompanyName,
                Debut = e.Debut,
                IsActive = e.IsActive,
                Instagram = e.Instagram,
                Youtube = e.Youtube,
                Spotify = e.Spotify,
                FollowersCount = e.FollowersCount
            };

            SetCurrentImages(e.CurrentProfileImagePath, e.CurrentCoverImagePath);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateArtistDto dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return await ReturnEditViewAsync(dto, ct);

            var result = await artistService.UpdateArtistAsync(dto, ct);

            if (!result.Succeeded)
            {
                var key = result.ErrorType == ErrorType.Conflict ? nameof(dto.Slug) : string.Empty;
                ModelState.AddModelError(key, result.Errors.FirstOrDefault() ?? "ویرایش ناموفق بود.");
                return await ReturnEditViewAsync(dto, ct);
            }

            TempData["Success"] = "اطلاعات هنرمند با موفقیت ویرایش شد.";
            return RedirectToAction(nameof(Index), "Artist", new { area = "Admin" });
        }
        #endregion

        #region Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
        {
            var result = await artistService.DeleteArtistAsync(id, ct);

            if (!result.Succeeded)
            {
                TempData["Error"] = result.Errors.FirstOrDefault();
                return RedirectToAction(nameof(Index), "Artist", new { area = "Admin" });
            }

            if (result.Value == DeleteArtistOutcome.Deleted)
                TempData["Success"] = "هنرمند با موفقیت حذف شد.";
            else
                TempData["Warning"] = "این هنرمند آلبوم دارد، بنابراین حذف نشد و فقط غیرفعال شد.";

            return RedirectToAction(nameof(Index), "Artist", new { area = "Admin" });
        }

        #endregion

        #region Helper Methods
        private async Task<IActionResult> ReturnEditViewAsync(UpdateArtistDto dto, CancellationToken ct)
        {
            var current = await artistService.GetArtistForEditAsync(dto.Id, ct);
            SetCurrentImages(current.Value?.CurrentProfileImagePath, current.Value?.CurrentCoverImagePath);
            return View(dto);
        }

        private void SetCurrentImages(string? profilePath, string? coverPath)
        {
            ViewData["CurrentProfileImagePath"] = profilePath;
            ViewData["CurrentCoverImagePath"] = coverPath;
        }
        #endregion

        #region Create Action
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateArtistDto());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(15 * 1024 * 1024)]
        public async Task<IActionResult> Create(CreateArtistDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(dto);
            var result = await artistService.CreateArtistAsync(dto, ct);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);
                return View(dto);
            }
            TempData["Success"] = "هنرمند با موفقیت ثبت شد";
            return RedirectToAction(nameof(Index), "Artist", new { area = "Admin" });
        }

        #endregion

    }
}
