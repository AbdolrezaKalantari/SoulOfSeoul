using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Track
{
    public class AddTrackDto
    {
        [Required(ErrorMessage = "آلبوم را انتخاب کنید")]
        public Guid AlbumId { get; set; }

        [Required(ErrorMessage = "اسلاگ را وارد کنید")]
        [StringLength(150)]
        [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$",
            ErrorMessage = "اسلاگ فقط شامل حروف کوچک انگلیسی، عدد و خط تیره باشد")]
        public string Slug { get; set; } = string.Empty;

        [Required(ErrorMessage = "عنوان انگلیسی را وارد کنید")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "عنوان فارسی را وارد کنید")]
        [StringLength(200)]
        public string TitleFa { get; set; } = string.Empty;

        public string? Lyrics { get; set; }

        [Required(ErrorMessage = "شماره ترک را وارد کنید")]
        [Range(1, 999, ErrorMessage = "شماره ترک بین ۱ تا ۹۹۹ باشد")]
        public int TrackNumber { get; set; }

        public bool IsPublished { get; set; } = true;

        [Required(ErrorMessage = "فایل صوتی را انتخاب کنید")]
        public IFormFile? AudioFile { get; set; }
    }

}
