using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Application.DTOs.Artist
{
    public class ArtistCardDto
    {
        public Guid Id { get; init; }
        public string Slug { get; init; } = default!;
        public string Name { get; init; } = default!;
        public string? NameFa { get; init; }
        public string? NativeName { get; init; }
        public ArtistType ArtistType { get; init; }
        public string ArtistTypeTitle { get; init; } = default!;
        public string? Country { get; init; }
        public string? CompanyName { get; init; }
        public string? CoverImagePath { get; init; }
        public int FollowersCount { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
