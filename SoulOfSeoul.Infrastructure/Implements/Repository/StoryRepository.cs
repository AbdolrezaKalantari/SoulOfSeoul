using Microsoft.EntityFrameworkCore;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;
using SoulOfSeoul.Infrastructure.AppContext;

namespace SoulOfSeoul.Infrastructure.Implements.Repository
{
    public class StoryRepository(SoulOfSeoulContext context) : IStoryRepository
    {
        public Task<List<Story>> GetExpiredAsync(DateTime cutoff, int take, CancellationToken ct = default)
        {
            return context.Stories
                .AsNoTracking()
                .Where(x => x.ExpiresAt <= cutoff)
                .OrderBy(x => x.ExpiresAt)
                .Take(take)
                .ToListAsync(ct);
        }

        public Task<int> DeleteByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct = default)
        {
            return context.Stories.Where(x => ids.Contains(x.Id)).ExecuteDeleteAsync(ct);
        }

        public async Task CreateAsync(Story model, CancellationToken ct = default)
        {
            await context.AddAsync(model, ct);
        }

        public void Delete(Story model)
        {
            context.Stories.Remove(model);
        }

        public Task<int> DeleteExpiredAsync(CancellationToken ct = default)
        {
            return context.Stories.Where(x => x.ExpiresAt <= DateTime.UtcNow).ExecuteDeleteAsync(ct);
        }

        public Task<List<Story>> GetActiveAsync(int take = 10, CancellationToken ct = default)
        {
            take = Math.Clamp(take, 1, 50);
            return context.Stories.AsNoTracking().Where(x => x.IsActive && x.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(x => x.CreatedAt).Take(take = Math.Clamp(take, 1, 50)).ToListAsync();
        }

        public async Task<Story?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await context.Stories.FindAsync(id, ct);
        }

        public Task<Story?> GetByIdReadOnlyAsync(Guid id, CancellationToken ct = default)
        {
            return context.Stories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<(List<Story> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken ct = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);
            int total = await context.Stories.CountAsync(ct);
            List<Story> items = await context.Stories.AsNoTracking().OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

            return (items, total);
        }

        public void Update(Story model)
        {
            context.Stories.Entry(model).State = EntityState.Modified;
        }
    }
}
