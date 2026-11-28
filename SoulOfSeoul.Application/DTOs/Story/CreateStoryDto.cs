using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Story
{
    public class CreateStoryDto
    {
        [Required(ErrorMessage = "عنوان الزامی است.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "عنوان باید بین ۲ تا ۱۰۰ کاراکتر باشد.")]
        public string Title { get; set; } = string.Empty;
        [StringLength(500, ErrorMessage = "توضیحات حداکثر ۵۰۰ کاراکتر است.")]
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "تصویر کاور الزامی است.")]
        public IFormFile? CoverFile { get; set; }
        [Required(ErrorMessage = "فایل محتوا الزامی است.")]
        public IFormFile? ContentFile { get; set; }
        public bool IsVideo { get; set; }
        public bool IsActive { get; set; } = true;
    }
}