using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Domain.Interfaces
{
    public interface ITrackRepository
    {
        Task AddAsync(Track track, CancellationToken cancellationToken = default);
        Task<bool> SlugExistsAsync(string slug, CancellationToken ct = default);
        Task<bool> TrackNumberExistsAsync(Guid albumId, int trackNumber, CancellationToken ct = default);
        Task<List<Track>> GetByAlbumIdAsync(Guid albumId, CancellationToken ct = default);
        Task<List<Track>> GetAllWithAlbumAsync(CancellationToken ct = default);
        Task<Track?> GetByIdAsync(Guid id, CancellationToken ct = default);
        void Remove(Track track);
        Task<bool> SlugExistsForOtherAsync(string slug, Guid id, CancellationToken ct = default);
        Task<bool> TrackNumberExistsForOtherAsync(Guid albumId, short trackNumber, Guid id, CancellationToken ct = default);
        Task<Track?> GetPublishedWithAlbumArtistAsync(Guid id, CancellationToken ct = default);

    }
}
