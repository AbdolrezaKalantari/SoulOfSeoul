using Microsoft.AspNetCore.Http;
using SoulOfSeoul.Domain.Emuns;
using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Album
{
    public class EditAlbumDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "عنوان را وارد کنید.")]
        [StringLength(200, ErrorMessage = "عنوان باید حداکثر {1} کاراکتر باشد.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "عنوان فارسی باید حداکثر {1} کاراکتر باشد.")]
        public string? TitleFa { get; set; }

        [StringLength(100, ErrorMessage = "اسلاگ باید حداکثر {1} کاراکتر باشد.")]
        [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$", ErrorMessage = "اسلاگ فقط می‌تواند شامل حروف کوچک انگلیسی، عدد و خط تیره باشد.")]
        public string? Slug { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "تاریخ انتشار را وارد کنید.")]
        public DateOnly ReleaseDate { get; set; }

        [Required(ErrorMessage = "نوع آلبوم را انتخاب کنید.")]
        public AlbumType Type { get; set; }

        public bool IsPublished { get; set; }

        [Required(ErrorMessage = "هنرمند را انتخاب کنید.")]
        public Guid ArtistId { get; set; }

        public IFormFile? CoverFile { get; set; }
    }
}
