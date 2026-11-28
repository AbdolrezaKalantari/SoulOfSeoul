using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Domain.Entities
{
    public class Artist
    {
        public Guid Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string NativeName { get; set; } = string.Empty;
        public string NameFa { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string ProfileImagePath { get; set; } = string.Empty;
        public string CoverImagePath { get; set; } = string.Empty;
        public ArtistType ArtistType { get; set; } = ArtistType.Unknown;
        public string Country { get; set; } = string.Empty;
        public bool IsActive { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string InstagramUrl { get; set; } = string.Empty;
        public int FollowersCount { get; set; } = 0;
        public string? CompanyName { get; set; } = string.Empty;
        public DateOnly? Debut { get; set; }
        public string Youtube { get; set; } = string.Empty;
        public string Spotify { get; set; } = string.Empty;

        public virtual ICollection<Album> Albums { get; set; } = new List<Album>();
    }
}
