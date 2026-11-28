using Microsoft.AspNetCore.Http;
using SoulOfSeoul.Domain.Emuns;
using System.ComponentModel.DataAnnotations;

namespace SoulOfSeoul.Application.DTOs.Artist
{
    public class UpdateArtistDto
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "نام الزامی است.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [Range(0, int.MaxValue, ErrorMessage = "تعداد دنبال‌کننده نمی‌تواند منفی باشد.")]
        public int FollowersCount { get; set; }
        [StringLength(100)] public string? NativeName { get; set; }
        [StringLength(100)] public string? NameFa { get; set; }
        [StringLength(100)] public string? Slug { get; set; }
        [StringLength(4000)] public string? Bio { get; set; }

        public ArtistType ArtistType { get; set; }

        [StringLength(60)] public string? Country { get; set; }
        [StringLength(100)] public string? CompanyName { get; set; }

        public DateOnly? Debut { get; set; }
        public bool IsActive { get; set; }

        [StringLength(300)] public string? Instagram { get; set; }
        [StringLength(300)] public string? Youtube { get; set; }
        [StringLength(300)] public string? Spotify { get; set; }

        public IFormFile? ProfileImage { get; set; }
        public IFormFile? CoverImage { get; set; }
    }
}
