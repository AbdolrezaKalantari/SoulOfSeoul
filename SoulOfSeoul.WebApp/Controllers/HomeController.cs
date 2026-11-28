using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SoulOfSeoul.Application.DTOs.Contact;
using SoulOfSeoul.Application.Interfaces;

namespace SoulOfSeoul.WebApp.Controllers
{
    public class HomeController(IContactService contactService) : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("policies")]
        public IActionResult WebsitePolicies() => View();

        [HttpGet("privacy")]
        public IActionResult Privacy() => View();

        #region Contact Us Actions
        [HttpGet("contact-us")]
        public IActionResult ContactUs() => View(new CreateContactDto());

        [ValidateAntiForgeryToken]
        [HttpPost("contact-us")]
        [EnableRateLimiting("IpBasedPolicy")]
        public async Task<IActionResult> ContactUs([FromForm] CreateContactDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var result = await contactService.CreateAsync(dto, Ct);

            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(dto);
            }

            SetSuccess("پیام شما با موفقیت ارسال شد. در اسرع وقت پاسخ می‌دهیم.");
            return RedirectToAction(nameof(ContactUs));
        }


        #endregion
    }
}
