using SoulOfSeoul.Domain.Entities;
using System.Security.Claims;

namespace SoulOfSeoul.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
