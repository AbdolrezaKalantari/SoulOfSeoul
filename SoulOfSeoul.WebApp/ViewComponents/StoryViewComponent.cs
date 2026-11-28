using Microsoft.AspNetCore.Mvc;
using SoulOfSeoul.Application.Interfaces;

namespace SoulOfSeoul.WebApp.ViewComponents
{
    public class StoryViewComponent(IStoryService storyService, ILogger<StoryViewComponent> logger) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(int take = 10)
        {
            var result = await storyService.GetActiveStoriesAsync(take, HttpContext.RequestAborted);
            if (!result.Succeeded)
            {
                logger.LogWarning("Failed to load stories: {Errors}", string.Join(" | ", result.Errors));
                return Content(string.Empty);
            }

            if (result.Value.Count == 0)
                return Content(string.Empty);

            return View(result.Value);
        }
    }
}
