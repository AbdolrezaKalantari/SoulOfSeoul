namespace SoulOfSeoul.WebApp.Models
{
    public class VerifyEmailViewModel
    {
        public bool Succeeded { get; init; }
        public string Message { get; init; } = string.Empty;
        public string? Email { get; init; }
    }
}
