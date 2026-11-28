using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Domain.Interfaces
{
    public interface IStoryRepository
    {
        Task CreateAsync(Story model, CancellationToken ct = default);
        void Delete(Story model);
        Task<List<Story>> GetExpiredAsync(DateTime cutoff, int take, CancellationToken ct = default);
        Task<int> DeleteByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct = default);
        void Update(Story model);
        Task<Story?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Story?> GetByIdReadOnlyAsync(Guid id, CancellationToken ct = default);
        Task<List<Story>> GetActiveAsync(int take = 10, CancellationToken ct = default);
        Task<(List<Story> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
        Task<int> DeleteExpiredAsync(CancellationToken ct = default);

    }
}
