using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoulOfSeoul.Application.DTOs.Contact;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOnly")]
    public class ContactController(IContactService contactService) : Controller
    {
        private const int pageSize = 20;

        #region Index Action
        public async Task<IActionResult> Index(ContactMessageStatus? status, int page = 1, CancellationToken cancellationToken = default)
        {
            var result = await contactService.GetPagedAsync(status, page, pageSize, cancellationToken);
            if (!result.Succeeded || result.Value is null)
            {
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "خطا در دریافت پیام‌ها";
                return RedirectToAction("Index", "Admin");
            }
            ViewData["Status"] = status;
            return View(result.Value);
        }
        #endregion

        #region Detaile Action
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await contactService.GetDetailAsync(id, cancellationToken);
            if (!result.Succeeded || result.Value is null)
            {
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "پیام مورد نظر پیدا نشد ";
                return RedirectToAction(nameof(Index));
            }
            return View(result.Value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply([FromForm] ReplyContactDto dto, CancellationToken cancellationToken = default)
        {
            var result = await contactService.ReplyAsync(dto, cancellationToken);
            if (!result.Succeeded)
            {
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "ثبت پاسخ انجام نشد";
                return RedirectToAction(nameof(Details), new { id = dto.Id });
            }
            TempData["Success"] = "پاسخ با موفقیت ثبت شد";
            return RedirectToAction(nameof(Details), new { id = dto.Id });
        }


        #endregion

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAllReplied(CancellationToken cancellationToken = default)
        {
            var result = await contactService.DeleteAllRepliedAsync(cancellationToken);
            if (!result.Succeeded)
            {
                TempData["Error"] = result.Errors.FirstOrDefault() ?? "حذف پیام ها ممکن نشد ";
            }
            else
            {
                TempData["Success"] = "پیام ها با موفقیت حذف شدند";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
