using SoulOfSeoul.Application.DTOs.Auth;
using SoulOfSeoul.Application.Interfaces;
using System.IdentityModel.Tokens.Jwt;

namespace SoulOfSeoul.WebApp.Helpers
{
    public class TokenRefreshMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext ctx, IAuthService authService)
        {
            if (ctx.Request.Cookies.TryGetValue("access_token", out var access) &&
                ctx.Request.Cookies.TryGetValue("refresh_token", out var refresh))
            {
                JwtSecurityToken? jwt = null;
                try { jwt = new JwtSecurityTokenHandler().ReadJwtToken(access); } catch { }

                if (jwt is not null && jwt.ValidTo < DateTime.UtcNow.AddMinutes(1))
                {
                    var result = await authService.RefreshAsync(
                        new RefreshDto { AccessToken = access, RefreshToken = refresh },
                        ctx.RequestAborted);

                    if (result.Succeeded)
                    {
                        var opts = new CookieOptions
                        {
                            HttpOnly = true,
                            Secure = true,
                            SameSite = SameSiteMode.Strict,
                            Expires = DateTimeOffset.UtcNow.AddDays(7)
                        };
                        ctx.Response.Cookies.Append("access_token", result.Value!.AccessToken, opts);
                        ctx.Response.Cookies.Append("refresh_token", result.Value!.RefreshToken, opts);
                        ctx.Items["access_token"] = result.Value!.AccessToken;
                    }
                }
            }
            await next(ctx);
        }
    }

}
