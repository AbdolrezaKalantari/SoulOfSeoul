using Microsoft.AspNetCore.Http;
using SoulOfSeoul.Domain.Emuns;
using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Album
{
    public class AddAlbumDto
    {
        [StringLength(100, ErrorMessage = "اسلاگ باید حداکثر {1} کاراکتر باشد.")]
        [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$",
          ErrorMessage = "اسلاگ فقط می‌تواند شامل حروف کوچک انگلیسی، عدد و خط تیره باشد.")]
        public string? Slug { get; set; } = string.Empty;

        [Required(ErrorMessage = "عنوان انگلیسی الزامی است.")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "عنوان باید حداکثر {1} کاراکتر باشد.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "عنوان فارسی الزامی است.")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "عنوان فارسی باید حداکثر {1} کاراکتر باشد.")]
        public string TitleFa { get; set; } = string.Empty;

        [StringLength(4000, ErrorMessage = "توضیحات باید حداکثر {1} کاراکتر باشد.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "تصویر کاور را وارد کنید")]
        public IFormFile? CoverFile { get; set; }

        [Required(ErrorMessage = "تاریخ انتشار الزامی است.")]
        public DateOnly ReleaseDate { get; set; }

        [Required(ErrorMessage = "نوع آلبوم الزامی است.")]
        [EnumDataType(typeof(AlbumType), ErrorMessage = "نوع آلبوم نامعتبر است.")]
        public AlbumType Type { get; set; }

        public bool IsPublished { get; set; } = true;

        [Required(ErrorMessage = "شناسه هنرمند الزامی است.")]
        public Guid ArtistId { get; set; }
    }
}
