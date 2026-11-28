namespace SoulOfSeoul.Application.DTOs.Auth
{
    public class LoginResultDto
    {
        public string AccessToken { get; init; } = default!;
        public string RefreshToken { get; init; } = default!;
    }
}
