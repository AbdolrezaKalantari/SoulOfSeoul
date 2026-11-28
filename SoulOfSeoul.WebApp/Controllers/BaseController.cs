using Microsoft.AspNetCore.Mvc;
using SoulOfSeoul.Application.Common.Errors;
using SoulOfSeoul.Application.Common.Results;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
namespace SoulOfSeoul.WebApp.Controllers
{

    public class BaseController : Controller
    {
        protected Guid? CurrentUserId =>
     Guid.TryParse(
         User.FindFirstValue(JwtRegisteredClaimNames.Sub)
         ?? User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        protected bool IsAuthenticated => User.Identity?.IsAuthenticated == true;

        protected string? CurrentUsername => User.Identity?.Name;

        protected string? ClientIp => HttpContext.Connection.RemoteIpAddress?.ToString();

        protected string? UserAgent => Request.Headers.UserAgent.ToString();

        protected CancellationToken Ct => HttpContext.RequestAborted;

        protected IActionResult FromResult<T>(Result<T> result) =>
            result.Succeeded ? Ok(result.Value) : ToError(result);

        protected IActionResult FromResult(Result result) =>
            result.Succeeded ? NoContent() : ToError(result);

        protected IActionResult ToError(Result result) => result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(new { result.Errors }),
            ErrorType.Validation => BadRequest(new { result.Errors }),
            ErrorType.Conflict => Conflict(new { result.Errors }),
            ErrorType.Unauthorized => Unauthorized(),
            ErrorType.Forbidden => Forbid(),
            _ => StatusCode(500, new { Errors = new[] { "خطای داخلی سرور" } })
        };

        protected void AddErrors(Result result)
        {
            foreach (var e in result.Errors)
                ModelState.AddModelError(string.Empty, e);
        }

        protected IActionResult RedirectToLocal(string? returnUrl, string fallbackAction, string fallbackController) =>
            !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction(fallbackAction, fallbackController);

        protected void SetAuthCookie(string name, string value, DateTimeOffset expires) =>
            Response.Cookies.Append(name, value, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expires
            });

        protected void DeleteAuthCookie(string name) =>
            Response.Cookies.Delete(name, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            });

        protected void SetSuccess(string message) => TempData["Success"] = message;
        protected void SetError(string message) => TempData["Error"] = message;
    }
}
