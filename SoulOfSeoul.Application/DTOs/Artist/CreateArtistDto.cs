using Microsoft.AspNetCore.Http;
using SoulOfSeoul.Domain.Emuns;
using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Artist
{
    public class CreateArtistDto
    {
        [MaxLength(100, ErrorMessage = "طول اسلاگ نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.")]
        [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "اسلاگ فقط می‌تواند شامل حروف انگلیسی کوچک، عدد و خط تیره (-) باشد و نباید با خط تیره شروع یا تمام شود.")]
        public string? Slug { get; set; } = string.Empty;
        [MaxLength(100, ErrorMessage = "طول نام کمپانی نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.")]
        public string? CompanyName { get; set; } = string.Empty;
        [Required(ErrorMessage = "نام هنرمند الزامی است.")]
        [MaxLength(200, ErrorMessage = "نام هنرمند نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.")]
        public string Name { get; set; } = string.Empty;
        [MaxLength(200, ErrorMessage = "نام اصلی نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.")]
        public string? NativeName { get; set; } = string.Empty;
        [MaxLength(200, ErrorMessage = "نام فارسی نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.")]
        public string? NameFa { get; set; } = string.Empty;
        [MaxLength(2000, ErrorMessage = "بیوگرافی نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد.")]
        public string? Bio { get; set; } = string.Empty;
        [Required(ErrorMessage = "تصویر پروفایل الزامی است.")]
        public IFormFile? ProfileImage { get; set; }
        [Required(ErrorMessage = "تصویر کاور الزامی است.")]
        public IFormFile? CoverImage { get; set; }
        [EnumDataType(typeof(ArtistType), ErrorMessage = "نوع هنرمند نامعتبر است.")]
        public ArtistType ArtistType { get; set; } = ArtistType.Unknown;
        [MaxLength(100, ErrorMessage = "نام کشور نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.")]
        public string? Country { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        [MaxLength(500, ErrorMessage = "آدرس اینستاگرام نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.")]
        public string? Instagram { get; set; } = string.Empty;
        [MaxLength(500, ErrorMessage = "آدرس یوتیوب نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.")]
        public string? Youtube { get; set; } = string.Empty;
        [MaxLength(500, ErrorMessage = "آدرس اسپاتیفای نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.")]
        public string? Spotify { get; set; } = string.Empty;
        public DateOnly? Debut { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "تعداد دنبال‌کننده نامعتبر است.")]
        public int FollowersCount { get; set; }

    }
}
