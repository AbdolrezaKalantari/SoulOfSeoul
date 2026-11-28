using SoulOfSeoul.Application.DTOs.Album;
using SoulOfSeoul.Application.DTOs.Artist;

namespace SoulOfSeoul.Application.Interfaces;

public interface IAlbumService
{
    Task<Result<Guid>> AddAlbumAsync(AddAlbumDto dto, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<AlbumListItemDto>>> GetAllForAdminAsync(CancellationToken cancellationToken = default);
    Task<Result<AlbumEditDetailsDto>> GetForEditAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(EditAlbumDto dto, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<AlbumListPageDto>> GetPublishedAlbumsAsync(CancellationToken cancellationToken = default);
    Task<Result<AlbumDetailsDto>> GetAlbumDetailsAsync(string slug, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ArtistAlbumDto>>> GetAlbumsByArtistIdAsync(
        Guid artistId,
        CancellationToken cancellationToken = default);
}
