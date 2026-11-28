using Microsoft.EntityFrameworkCore;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;

namespace SoulOfSeoul.Infrastructure.Implements.Repository
{
    public class TrackRepository(AppContext.SoulOfSeoulContext context) : ITrackRepository
    {
        public async Task AddAsync(Track track, CancellationToken cancellationToken = default)
        {
            await context.AddAsync(track, cancellationToken);
        }

        public Task<List<Track>> GetByAlbumIdAsync(Guid albumId, CancellationToken ct = default)
        {
            return context.Tracks.AsNoTracking().Where(t => t.AlbumId == albumId)
                .OrderBy(t => t.TrackNumber).ToListAsync(ct);
        }

        public Task<bool> SlugExistsAsync(string slug, CancellationToken ct = default)
        {
            return context.Tracks.AnyAsync(t => t.Slug == slug, ct);
        }

        public Task<bool> TrackNumberExistsAsync(Guid albumId, int trackNumber, CancellationToken ct = default)
        {
            return context.Tracks.AnyAsync(t => t.AlbumId == albumId && t.TrackNumber == trackNumber, ct);
        }

        public async Task<List<Track>> GetAllWithAlbumAsync(CancellationToken ct = default)
        {
            return await context.Tracks
                .AsNoTracking()
                .Include(t => t.Album)
                .OrderBy(t => t.Album.TitleFa)
                .ThenBy(t => t.TrackNumber)
                .ToListAsync(ct);
        }
        public async Task<Track?> GetByIdAsync(Guid id, CancellationToken ct = default)
    => await context.Tracks.FirstOrDefaultAsync(t => t.Id == id, ct);

        public void Remove(Track track) => context.Tracks.Remove(track);

        public Task<bool> SlugExistsForOtherAsync(string slug, Guid id, CancellationToken ct = default)
    => context.Tracks.AnyAsync(t => t.Slug == slug && t.Id != id, ct);

        public Task<bool> TrackNumberExistsForOtherAsync(Guid albumId, short trackNumber, Guid id, CancellationToken ct = default)
            => context.Tracks.AnyAsync(t => t.AlbumId == albumId && t.TrackNumber == trackNumber && t.Id != id, ct);

        public Task<Track?> GetPublishedWithAlbumArtistAsync(Guid id, CancellationToken ct = default)
    => context.Tracks
        .Include(x => x.Album).ThenInclude(a => a.Artist)
        .FirstOrDefaultAsync(x => x.Id == id && x.IsPublished && x.Album.IsPublished, ct);


    }
}
