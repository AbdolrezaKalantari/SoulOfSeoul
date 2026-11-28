using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Domain.Interfaces
{
    public interface IAlbumRepository
    {
        Task AddAsync(Album album, CancellationToken cancellationToken);
        Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default);
        Task<List<Album>> GetAllAsync(CancellationToken ct = default);
        Task<Album?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Album?> GetByIdNoTrackingAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> SlugExitstAsync(string slug, Guid ExcludeId, CancellationToken ct = default);
        void Remove(Album album);
        Task<bool> HasTracksAsync(Guid albumId, CancellationToken ct = default);
        Task<List<Album>> GetPublishedWithArtistAsync(CancellationToken ct = default);
        Task<Album?> GetPublishedBySlugAsync(string slug, CancellationToken ct = default);
        Task<IReadOnlyList<Album>> GetPublishedByArtistIdAsync(Guid artistId, CancellationToken ct = default);
        ///////////////////////////////////
        Task<IReadOnlyList<Album>> GetLatestAsync(int count = 10, CancellationToken ct = default);
        Task<IReadOnlyList<Album>> GetLatestOstAsync(int count = 10, CancellationToken ct = default);
        Task<IReadOnlyList<Album>> GetLatestRingtonesAsync(int count = 10, CancellationToken ct = default);
        Task<IReadOnlyList<Album>> GetLatestByCountryAsync(IReadOnlyCollection<string> countries, int count = 10, CancellationToken ct = default);
        Task<IReadOnlyList<Album>> GetLatestKoreanAsync(int count = 10, CancellationToken ct = default);
        Task<IReadOnlyList<Album>> GetLatestChineseAsync(int count = 10, CancellationToken ct = default);
        Task<IReadOnlyList<Album>> GetLatestJapaneseAsync(int count = 10, CancellationToken ct = default);

    }
}
