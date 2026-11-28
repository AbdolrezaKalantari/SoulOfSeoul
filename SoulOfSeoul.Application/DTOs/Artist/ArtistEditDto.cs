using SoulOfSeoul.Domain.Emuns;
using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Artist
{
    public class ArtistEditDto
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "نام الزامی است.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string? NativeName { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "تعداد دنبال‌کننده نمی‌تواند منفی باشد.")]
        public int FollowersCount { get; set; }

        [StringLength(100)]
        public string? NameFa { get; set; }

        [StringLength(100)]
        public string? Slug { get; set; }

        [StringLength(4000)]
        public string? Bio { get; set; }

        public ArtistType ArtistType { get; set; }

        [StringLength(60)]
        public string? Country { get; set; }

        [StringLength(100)]
        public string? CompanyName { get; set; }

        public DateOnly? Debut { get; set; }
        public bool IsActive { get; set; }

        [StringLength(300)] public string? Instagram { get; set; }
        [StringLength(300)] public string? Youtube { get; set; }
        [StringLength(300)] public string? Spotify { get; set; }

        // فقط برای نمایش تصویر فعلی در فرم
        public string? CurrentProfileImagePath { get; set; }
        public string? CurrentCoverImagePath { get; set; }
    }
}
