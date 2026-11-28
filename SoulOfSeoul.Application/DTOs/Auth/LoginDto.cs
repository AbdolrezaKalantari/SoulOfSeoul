using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Auth
{
    public class LoginDto
    {
        [Display(Name = "نام کاربری یا ایمیل")]
        public string Identifier { get; set; } = string.Empty;
        [Display(Name = "رمز عبور")]
        public string Password { get; set; } = string.Empty;
    }
}
