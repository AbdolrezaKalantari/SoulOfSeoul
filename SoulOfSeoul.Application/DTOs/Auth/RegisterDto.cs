namespace SoulOfSeoul.Application.DTOs.Auth
{
    using System.ComponentModel.DataAnnotations;

    public class RegisterDto
    {
        [Required(ErrorMessage = "{0} را وارد کنید")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد")]
        [Display(Name = "نام کاربری")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} را وارد کنید")]
        [MinLength(8, ErrorMessage = "{0} باید حداقل {1} کاراکتر باشد")]
        [MaxLength(100, ErrorMessage = "{0} نباید بیشتر از {1} کاراکتر باشد")]
        [Display(Name = "رمز عبور")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} را وارد کنید")]
        [EmailAddress(ErrorMessage = "فرمت {0} صحیح نیست")]
        [MaxLength(256, ErrorMessage = "{0} نباید بیشتر از {1} کاراکتر باشد")]
        [Display(Name = "ایمیل")]
        public string Email { get; set; } = string.Empty;
    }

}
