using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SoulOfSeoul.Application.DTOs.Auth;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.WebApp.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SoulOfSeoul.WebApp.Controllers
{
    public class AuthController(IAuthService authService) : BaseController
    {
        #region Login Actions
        [HttpGet("login")]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginDto());
        }

        [HttpPost("login")]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("IpBasedPolicy")]
        public async Task<IActionResult> Login(LoginDto model, string? returnUrl = null, CancellationToken ct = default)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid)
                return View(model);
            var result = await authService.LoginAsync(model, ct);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            };
            var tokens = result.Value!;
            Response.Cookies.Append("access_token", tokens.AccessToken, cookieOptions);
            Response.Cookies.Append("refresh_token", tokens.RefreshToken, cookieOptions);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        #endregion

        #region register Actions

        [HttpGet("register")]
        public IActionResult Register(string? returnUrl = null)
        {
            return View(new RegisterDto());
        }

        [HttpPost("register")]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("IpBasedPolicy")]
        public async Task<IActionResult> Register(RegisterDto model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await authService.RegisterAsync(model, ct);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);
                return View(model);
            }

            TempData["Success"] = "ثبت‌نام انجام شد. اکنون می‌توانید وارد شوید.";
            return RedirectToAction(nameof(Login));
        }

        #endregion

        #region Email Verify Actons
        [HttpGet("verify-email")]
        public async Task<IActionResult> VerifyEmail(string? email, string? token, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            {
                return View(new VerifyEmailViewModel
                {
                    Succeeded = false,
                    Message = "لینک تایید نا معتبر است"
                });
            }
            var result = await authService.VerifyEmailAsync(email, token, ct);

            return View(new VerifyEmailViewModel
            {
                Succeeded = result.Succeeded,
                Email = email,
                Message = result.Succeeded
            ? "ایمیل شما با موفقیت تأیید شد."
            : result.Errors.FirstOrDefault() ?? "تأیید ایمیل ناموفق بود."
            });
        }

        [HttpGet("resend-verification")]
        public IActionResult ResendVerification(string? email = null)
        {
            return View(new ResendVerificationDto { Email = email ?? string.Empty });
        }

        [HttpPost("resend-verification")]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("IpBasedPolicy")]
        public async Task<IActionResult> ResendVerification(ResendVerificationDto model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await authService.ResendVerificationEmailAsync(model.Email, ct);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Errors.FirstOrDefault() ?? "خطایی رخ داد.");
                return View(model);
            }
            TempData["Info"] = "اگر این ایمیل ثبت شده و تأیید نشده باشد، لینک جدید ارسال می‌شود.";
            return RedirectToAction(nameof(ResendVerification));
        }

        #endregion

        #region ChangePassword Actions
        [HttpGet("change-password")]
        [Authorize]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordDto());
        }

        [HttpPost("change-password")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);
            var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                  ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
                return RedirectToAction(nameof(Login));
            var result = await authService.ChangePasswordAsync(userId, model, ct);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }
            Response.Cookies.Delete("access_token");
            Response.Cookies.Delete("refresh_token");

            TempData["Success"] = "رمز عبور با موفقیت تغییر کرد. به صفحه ورود هدایت می شودید ...";
            return RedirectToAction(nameof(Login));
        }
        #endregion

        #region  ForgotPassword Actions
        [HttpGet("forgot-password")]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordDto());
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("IpBasedPolicy")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await authService.ForgotPasswordAsync(model, ct);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);
                return View(model);
            }
            TempData["Success"] = "اگر ایمیل وارد شده در سیستم وجود داشته باشد، لینک بازیابی رمز عبور برایتان ارسال می‌شود.";
            return RedirectToAction(nameof(Login));
        }

        #endregion

        #region ResetPassword Action
        [HttpGet("reset-password")]
        [AllowAnonymous]
        public IActionResult ResetPassword(string? email, string? token)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            {
                TempData["Error"] = "لینک بازیابی نامعتبر است";
                return RedirectToAction(nameof(Login));
            }
            return View(new ResetPasswordDto { Email = email, Token = token });
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("IpBasedPolicy")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await authService.ResetPasswordAsync(model, ct);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            Response.Cookies.Delete("access_token");
            Response.Cookies.Delete("refresh_token");

            TempData["Success"] = "رمز عبور با موفقیت تغییر کرد. اکنون می‌توانید وارد شوید.";
            return RedirectToAction(nameof(Login));
        }

        #endregion

        #region Logout Action
        [HttpPost("logout")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            if (Request.Cookies.TryGetValue("refresh_token", out var refreshToken) && !string.IsNullOrEmpty(refreshToken))
                await authService.LogoutAsync(refreshToken, ct);

            DeleteAuthCookie("access_token");
            DeleteAuthCookie("refresh_token");

            return RedirectToAction("Index", "Home");
        }
        #endregion

        #region Refresh Token Action
        [HttpPost("refresh")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("IpBasedPolicy")]
        public async Task<IActionResult> RefreshToken(CancellationToken ct)
        {
            if (!Request.Cookies.TryGetValue("access_token", out var accessToken) ||
                !Request.Cookies.TryGetValue("refresh_token", out var refreshToken))
            {
                return Unauthorized(new { message = "توکن‌های احراز هویت یافت نشد" });
            }

            var dto = new RefreshDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };

            var result = await authService.RefreshAsync(dto, ct);

            if (!result.Succeeded)
            {
                DeleteAuthCookie("access_token");
                DeleteAuthCookie("refresh_token");
                return Unauthorized(new { message = result.Errors.FirstOrDefault() ?? "توکن نامعتبر است" });
            }

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            };

            var tokens = result.Value!;
            Response.Cookies.Append("access_token", tokens.AccessToken, cookieOptions);
            Response.Cookies.Append("refresh_token", tokens.RefreshToken, cookieOptions);

            return Ok(new { message = "توکن با موفقیت تمدید شد" });
        }
        #endregion


    }
}
