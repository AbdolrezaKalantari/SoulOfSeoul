using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Domain.Interfaces
{
    public interface IArtistRepository
    {
        Task AddAsync(Artist artist, CancellationToken ct);
        Task<List<Artist>> GetAllAsync(CancellationToken ct = default);
        Task<bool> ExistsBySlugAsync(string slug, CancellationToken ct);
        Task<(List<Artist> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
        Task<bool> ExistsBySlugExceptAsync(string slug, Guid id, CancellationToken ct = default);
        Task<Artist?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Artist?> GetBySlug(string slug, CancellationToken ct = default);
        void Remove(Artist artist);
        Task<bool> HasAlbumsAsync(Guid artistId, CancellationToken ct = default);
    }
}
