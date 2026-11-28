namespace SoulOfSeoul.Application.DTOs.Auth
{
    public class RefreshDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
