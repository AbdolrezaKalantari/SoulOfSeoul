using Microsoft.EntityFrameworkCore;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;

namespace SoulOfSeoul.Infrastructure.Implements.Repository
{
    public class ArtistRepository(AppContext.SoulOfSeoulContext context) : IArtistRepository
    {
        public async Task AddAsync(Artist artist, CancellationToken ct)
        {
            await context.Artists.AddAsync(artist, ct);
        }
        public Task<bool> ExistsBySlugAsync(string slug, CancellationToken ct)
        => context.Artists.AnyAsync(a => a.Slug == slug, ct);
        public Task<Artist?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => context.Artists.FirstOrDefaultAsync(a => a.Id == id, ct);

        public Task<bool> ExistsBySlugExceptAsync(string slug, Guid id, CancellationToken ct = default)
            => context.Artists.AnyAsync(a => a.Slug == slug && a.Id != id, ct);


        public async Task<(List<Artist> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken ct = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            int total = await context.Artists.CountAsync(ct);

            List<Artist> items = await context.Artists
                .AsNoTracking()
                .OrderByDescending(a => a.CreatedAt)
                .ThenByDescending(a => a.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, total);
        }

        public void Remove(Artist artist)
        {
            context.Artists.Remove(artist);
        }
        public Task<bool> HasAlbumsAsync(Guid artistId, CancellationToken ct = default)
    => context.Albums.AnyAsync(a => a.ArtistId == artistId, ct);
        public Task<List<Artist>> GetAllAsync(CancellationToken ct = default)
    => context.Artists
        .AsNoTracking()
        .OrderByDescending(a => a.CreatedAt)
        .ThenByDescending(a => a.Id)
        .ToListAsync(ct);

        public async Task<Artist?> GetBySlug(string slug, CancellationToken ct = default)
        {
            return await context.Artists.FirstOrDefaultAsync(x => x.Slug == slug && x.IsActive == true, ct);
        }
    }
}
