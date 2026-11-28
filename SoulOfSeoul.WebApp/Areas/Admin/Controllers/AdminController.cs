using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Infrastructure.Logging;
using SoulOfSeoul.WebApp.Helpers;

namespace SoulOfSeoul.WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminOnly")]
    public class AdminController(InMemoryLogStore logStore, IDashboardService _dashboardService) : Controller
    {
        #region Main Actions
        public async Task<IActionResult> IndexAsync()
        {
            var result = await _dashboardService.GetStatsAsync(CancellationToken.None);

            if (result.Succeeded && result.Value is not null)
            {
                var s = result.Value;
                ViewData["TotalUsers"] = s.TotalUsers;
                ViewData["TotalStories"] = s.TotalStories;
                ViewData["TotalContacts"] = s.TotalContacts;
                ViewData["TodayViews"] = s.TodayViews;
                ViewData["ActiveUsers"] = s.ActiveUsers;
                ViewData["NewUsersToday"] = s.NewUsersToday;
                ViewData["ActiveStories"] = s.ActiveStories;
                ViewData["ExpiredStories"] = s.ExpiredStories;
                ViewData["NewContacts"] = s.NewContacts;
                ViewData["ReadContacts"] = s.ReadContacts;
                ViewData["RepliedContacts"] = s.RepliedContacts;
            }
            var logs = logStore.GetLatest(20, LogLevel.Warning);
            return View(logs);
        }

        [HttpGet]
        public IActionResult Logs()
        {
            var logs = logStore.GetLatest(20, LogLevel.Warning)
                .Select(l => new
                {
                    level = l.Level.ToString(),
                    time = l.TimeUtc.ToShamsi(),
                    message = l.Message
                });

            return Json(logs);
        }

        [HttpGet]
        public async Task<IActionResult> StorageAsync(CancellationToken ct)
        {
            var result = await _dashboardService.GetStorageInfoAsync(ct);

            if (!result.Succeeded || result.Value is null)
                return Json(new { ok = false });

            var v = result.Value;
            return Json(new { ok = true, used = v.UsedBytes, capacity = v.CapacityBytes, percent = v.Percent });
        }

        #endregion
    }
}
