using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Application.DTOs.Artist
{
    public record ArtistDetailsDto(
      Guid Id,
      string Name,
      string? NameFa,
      string NativeName,
      string Slug,
      string? Bio,
      string? ProfileImagePath,
      string? CoverImagePath,
      ArtistType Type,
      string? Country,
      string? Instagram,
      string? Youtube,
      string? Spotify,
      int FollowersCount,
      string? CompanyName,
      DateOnly? Debut
  );
}


