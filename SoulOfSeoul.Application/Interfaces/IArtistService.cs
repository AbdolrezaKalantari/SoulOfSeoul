using SoulOfSeoul.Application.DTOs.Album;
using SoulOfSeoul.Application.DTOs.Artist;

namespace SoulOfSeoul.Application.Interfaces;

public interface IArtistService
{
    Task<Result<Guid>> CreateArtistAsync(CreateArtistDto dto, CancellationToken cancellationToken = default);
    Task<Result<ArtistListDto>> GetArtistsAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Result<ArtistEditDto>> GetArtistForEditAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> UpdateArtistAsync(UpdateArtistDto dto, CancellationToken cancellationToken = default);
    Task<Result<DeleteArtistOutcome>> DeleteArtistAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ArtistListPageDto>> GetActiveArtistsAsync(CancellationToken cancellationToken = default);
    Task<Result<ArtistDetailsDto>> GetDetailsBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ArtistOptionDto>>> GetArtistOptionsAsync(CancellationToken cancellationToken = default);
}
