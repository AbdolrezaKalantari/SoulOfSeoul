using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoulOfSeoul.Application.DTOs.Contact;
using SoulOfSeoul.Application.DTOs.Story;
using SoulOfSeoul.Application.Interfaces;

namespace SoulOfSeoul.WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOnly")]
    public class StoryController(IStoryService storyService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int pageSize = 20, CancellationToken ct = default)
        {
            var result = await storyService.GetPagedAsync(page, pageSize, ct);

            if (!result.Succeeded)
            {
                TempData["Error"] = string.Join(" | ", result.Errors);
                return View(new PagedResult<StoryAdminListItemDto>(
                    Array.Empty<StoryAdminListItemDto>(), 0, 1, pageSize));
            }

            return View(result.Value!);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
        {
            var result = await storyService.DeleteStoryAsync(id, ct);

            if (result.Succeeded)
                TempData["Success"] = "استوری حذف شد.";
            else
                TempData["Error"] = string.Join(" | ", result.Errors);

            return RedirectToAction(nameof(Index));
        }

        #region Create Story Actions
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateStoryDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(55 * 1024 * 1024)]
        public async Task<IActionResult> Create(CreateStoryDto dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var result = await storyService.CreateStoryAsync(dto, ct);

            if (!result.Succeeded)
            {
                foreach (var e in result.Errors)
                    ModelState.AddModelError(string.Empty, e);
                return View(dto);
            }

            TempData["Success"] = "استوری با موفقیت ایجاد شد.";
            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
