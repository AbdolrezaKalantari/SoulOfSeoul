using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Auth
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "{0} را وارد کنید")]
        [Display(Name = "رمز عبور فعلی")]
        public string OldPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} را وارد کنید")]
        [MinLength(8, ErrorMessage = "{0} باید حداقل {1} کاراکتر باشد")]
        [MaxLength(100, ErrorMessage = "{0} نباید بیشتر از {1} کاراکتر باشد")]
        [Display(Name = "رمز عبور جدید")]
        public string NewPassword { get; set; } = string.Empty;

    }
}
