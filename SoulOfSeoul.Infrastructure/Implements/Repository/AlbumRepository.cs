using Microsoft.EntityFrameworkCore;
using SoulOfSeoul.Application.Common;
using SoulOfSeoul.Domain.Emuns;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;
using SoulOfSeoul.Infrastructure.AppContext;

namespace SoulOfSeoul.Infrastructure.Implements.Repository
{
    public class AlbumRepository(SoulOfSeoulContext context) : IAlbumRepository
    {
        public async Task AddAsync(Album album, CancellationToken cancellationToken)
        {
            await context.Albums.AddAsync(album, cancellationToken);
        }

        public async Task<IReadOnlyList<Album>> GetPublishedByArtistIdAsync(Guid artistId, CancellationToken ct = default)
        {
            return await context.Albums
                .AsNoTracking()
                .Include(a => a.Artist)
                .Where(a => a.ArtistId == artistId && a.IsPublished && a.Artist.IsActive)
                .OrderByDescending(a => a.ReleaseDate)
                .ThenByDescending(a => a.Id)
                .ToListAsync(ct);
        }


        public Task<List<Album>> GetAllAsync(CancellationToken ct = default)
        {
            return context.Albums.AsNoTracking()
                .Include(x => x.Artist)
                  .OrderByDescending(x => x.CreatedAt)
                  .ThenByDescending(x => x.Id).ToListAsync(ct);
        }

        public Task<List<Album>> GetPublishedWithArtistAsync(CancellationToken ct = default)
    => context.Albums
        .AsNoTracking()
        .Include(a => a.Artist)
        .Where(a => a.IsPublished && a.Artist.IsActive)
        .OrderByDescending(a => a.ReleaseDate)
        .ThenByDescending(a => a.Id)
        .ToListAsync(ct);


        public Task<Album?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return context.Albums.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public Task<Album?> GetByIdNoTrackingAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return context.Albums.AsNoTracking()
                 .Include(x => x.Artist).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public void Remove(Album album)
        {
            context.Albums.Remove(album);
        }
        public Task<bool> HasTracksAsync(Guid albumId, CancellationToken ct = default)
       => context.Tracks.AnyAsync(t => t.AlbumId == albumId, ct);

        public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default)
        {
            return context.Albums.AnyAsync(a => a.Slug == slug, cancellationToken);
        }

        public Task<bool> SlugExitstAsync(string slug, Guid ExcludeId, CancellationToken ct = default)
        {
            return context.Albums.AnyAsync(x => x.Slug == slug && x.Id != ExcludeId, ct);
        }

        public async Task<Album?> GetPublishedBySlugAsync(string slug, CancellationToken ct = default)
        {
            return await context.Albums
                .AsNoTracking()
                .Include(a => a.Artist)
                .Include(a => a.Tracks)
                .AsSplitQuery()
                .FirstOrDefaultAsync(a =>
                    a.Slug == slug &&
                    a.IsPublished &&
                    a.Artist.IsActive, ct);
        }

        public Task<IReadOnlyList<Album>> GetLatestAsync(int count = 10, CancellationToken ct = default)
       => TakeLatestAsync(PublishedQuery(), count, ct);

        public Task<IReadOnlyList<Album>> GetLatestOstAsync(int count = 10, CancellationToken ct = default)
      => TakeLatestAsync(PublishedQuery().Where(a => a.Type == AlbumType.OST), count, ct);

        public Task<IReadOnlyList<Album>> GetLatestRingtonesAsync(int count = 10, CancellationToken ct = default)
       => TakeLatestAsync(PublishedQuery().Where(a => a.Type == AlbumType.ringtone), count, ct);

        public Task<IReadOnlyList<Album>> GetLatestByCountryAsync(IReadOnlyCollection<string> countries, int count = 10, CancellationToken ct = default)
        => TakeLatestAsync(
            PublishedQuery().Where(a => countries.Contains(a.Artist.Country)),
            count, ct);

        public Task<IReadOnlyList<Album>> GetLatestKoreanAsync(int count = 10, CancellationToken ct = default)
       => GetLatestByCountryAsync(CountryNames.Korea, count, ct);


        public Task<IReadOnlyList<Album>> GetLatestChineseAsync(int count = 10, CancellationToken ct = default)
       => GetLatestByCountryAsync(CountryNames.China, count, ct);

        public Task<IReadOnlyList<Album>> GetLatestJapaneseAsync(int count = 10, CancellationToken ct = default)
         => GetLatestByCountryAsync(CountryNames.Japan, count, ct);


        private IQueryable<Album> PublishedQuery() =>
        context.Albums
            .AsNoTracking()
            .Where(a => a.IsPublished && a.Artist.IsActive);

        private async Task<IReadOnlyList<Album>> TakeLatestAsync(
            IQueryable<Album> query, int count, CancellationToken ct)
        {
            return await query
                .OrderByDescending(a => a.ReleaseDate)
                .ThenByDescending(a => a.CreatedAt)
                .Take(count)
                .Include(a => a.Artist)
                .ToListAsync(ct);
        }
    }
}