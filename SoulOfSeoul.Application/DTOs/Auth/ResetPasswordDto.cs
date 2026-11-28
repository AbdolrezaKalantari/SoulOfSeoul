using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Auth
{
    public class ResetPasswordDto
    {
        [Required(ErrorMessage = "{0} را وارد کنید")]
        [EmailAddress(ErrorMessage = "فرمت {0} صحیح نیست")]
        [MaxLength(256, ErrorMessage = "{0} نباید بیشتر از {1} کاراکتر باشد")]
        [Display(Name = "ایمیل")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "لینک بازیابی معتبر نیست")]
        [MaxLength(128, ErrorMessage = "لینک بازیابی معتبر نیست")]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} را وارد کنید")]
        [MinLength(8, ErrorMessage = "{0} باید حداقل {1} کاراکتر باشد")]
        [MaxLength(100, ErrorMessage = "{0} نباید بیشتر از {1} کاراکتر باشد")]
        [Display(Name = "رمز عبور جدید")]
        public string NewPassword { get; set; } = string.Empty;
    }
}
