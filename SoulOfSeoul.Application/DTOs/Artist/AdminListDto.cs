using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Application.DTOs.Artist
{
    public class ArtistListItemDto
    {
        public Guid Id { get; init; }
        public string Slug { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string NameFa { get; init; } = string.Empty;
        public string Country { get; init; } = string.Empty;
        public ArtistType ArtistType { get; init; }
        public string? ProfileImagePath { get; init; }
        public int FollowersCount { get; init; }
        public bool IsActive { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
