using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Auth
{
    public class ResendVerificationDto
    {
        [Required(ErrorMessage = "{0} را وارد کنید")]
        [EmailAddress(ErrorMessage = "فرمت {0} صحیح نیست")]
        [Display(Name = "ایمیل")]
        public string Email { get; set; } = string.Empty;

    }
}
