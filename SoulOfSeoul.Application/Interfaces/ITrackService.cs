using SoulOfSeoul.Application.DTOs.Track;

namespace SoulOfSeoul.Application.Interfaces;

public interface ITrackService
{
    Task<Result<Guid>> AddTrackAsync(AddTrackDto dto, CancellationToken cancellationToken = default);
    Task<Result<List<AlbumOptionDto>>> GetAlbumOptionsAsync(CancellationToken cancellationToken = default);
    Task<Result<List<TrackListItemDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result> DeleteTrackAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<UpdateTrackDto>> GetForEditAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> UpdateTrackAsync(UpdateTrackDto dto, CancellationToken cancellationToken = default);
    Task<Result<TrackDownloadDto>> GetDownloadInfoAsync(Guid id, CancellationToken cancellationToken = default);
}
