using Microsoft.AspNetCore.Mvc;
using SoulOfSeoul.Application.Interfaces;

namespace SoulOfSeoul.WebApp.ViewComponents
{
    public class ChineseAlbumsViewComponent(IHomeService homeService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var result = await homeService.GetHomePageAsync(HttpContext.RequestAborted);
            if (!result.Succeeded || result.Value.ChineseAlbums.Count == 0)
                return Content(string.Empty);

            return View(result.Value.ChineseAlbums);
        }
    }
}
