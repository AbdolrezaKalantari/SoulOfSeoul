using SoulOfSeoul.Domain.Emuns;
using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Contact
{
    public class CreateContactDto
    {
        [Required(ErrorMessage = "وارد کردن نام الزامی است.")]
        [StringLength(100, ErrorMessage = "طول نام بیشتر از 100 کاراکتر مجاز نیست")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "ایمیل خود را وارد کنید")]
        [EmailAddress(ErrorMessage = "آدرس معتبر ایمیل را وارد کنید")]
        [StringLength(254, ErrorMessage = "طول ایمیل نمیتواند بیشتر از 254 کاراکتر باشد ")]
        public string Email { get; set; } = string.Empty;
        [EnumDataType(typeof(ContactMessageSubject), ErrorMessage = "موضوع پیام معتبر نیست")]
        [Required(ErrorMessage = "موضوع را انتخاب کنید")]
        public ContactMessageSubject Subject { get; set; }
        [Required(ErrorMessage = "متن پیام خود را وارد کنید")]
        [MinLength(10, ErrorMessage = "متن پیام نمی تواند کم تر 10 کاراکتر باشد ")]
        [MaxLength(1000, ErrorMessage = "متن پیام نمی تواند بیشتر از 1000 کاراکتر باشد")]
        public string TextMessage { get; set; } = string.Empty;
    }
}
