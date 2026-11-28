using Microsoft.AspNetCore.Mvc;
using SoulOfSeoul.Application.Interfaces;

namespace SoulOfSeoul.WebApp.ViewComponents
{
    public class RingtoneAlbumsViewComponent(IHomeService homeService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var result = await homeService.GetHomePageAsync(HttpContext.RequestAborted);
            if (!result.Succeeded || result.Value.RingtoneAlbums.Count == 0)
                return Content(string.Empty);

            return View(result.Value.RingtoneAlbums);
        }
    }
}
