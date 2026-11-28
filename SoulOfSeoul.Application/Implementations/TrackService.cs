using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SoulOfSeoul.Application.DTOs.Track;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;

namespace SoulOfSeoul.Application.Implementations;

public sealed class TrackService(IUnitOfWork unitOfWork, IFtpFileStorageService ftpFileStorage, IAudioMetadataReader metadataReader,
    ILogger<TrackService> logger) : ITrackService
{
    private const long MaxAudioBytes = 50L * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".mp3", ".m4a", ".wav"];

    public async Task<Result<Guid>> AddTrackAsync(AddTrackDto dto, CancellationToken cancellationToken = default)
    {
        var file = dto.AudioFile;
        if (file is null || file.Length == 0)
            return Result<Guid>.Failure("فایل صوتی را انتخاب کنید", ErrorType.Validation, ErrorCodes.Validation);
        if (file.Length > MaxAudioBytes)
            return Result<Guid>.Failure("حجم فایل نباید بیشتر از 50 مگابایت باشد", ErrorType.Validation, ErrorCodes.Validation);
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return Result<Guid>.Failure("فقط فرمت های wav,mp3,m4a مجاز است", ErrorType.Validation, ErrorCodes.Validation);
        var album = await unitOfWork.AlbumRepository.GetByIdAsync(dto.AlbumId, cancellationToken);
        if (album is null)
            return Result<Guid>.Failure("آلبوم مورد نظر یافت نشد", ErrorType.NotFound, ErrorCodes.NotFound);
        var slug = dto.Slug.Trim().ToLowerInvariant();
        if (await unitOfWork.TrackRepository.SlugExistsAsync(slug, cancellationToken))
            return Result<Guid>.Failure("ترکی با این اسلاگ از قبل وجود دارد", ErrorType.Conflict);
        if (await unitOfWork.TrackRepository.TrackNumberExistsAsync(dto.AlbumId, dto.TrackNumber, cancellationToken))
            return Result<Guid>.Failure("این شماره ترک در آلبوم از قبل ثبت شده است", ErrorType.Conflict);

        await using var stream = file.OpenReadStream();
        if (!await AudioSignatureValidator.IsValidAudioAsync(stream, extension, cancellationToken))
            return Result<Guid>.Failure("محتوای فایل با فرمت صوتی معتبر مطابقت ندارد", ErrorType.Validation);

        var duration = metadataReader.GetDuration(stream, file.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var audioPath = await ftpFileStorage.UploadFileAsync(stream, fileName, "tracks", cancellationToken);

        try
        {
            var track = new Track
            {
                Slug = slug,
                Title = dto.Title.Trim(),
                TitleFa = dto.TitleFa.Trim(),
                Lyrics = string.IsNullOrWhiteSpace(dto.Lyrics) ? null : dto.Lyrics.Trim(),
                AudioFilePath = audioPath,
                AudioDuration = duration,
                FileSizeBytes = file.Length,
                TrackNumber = (short)dto.TrackNumber,
                IsPublished = dto.IsPublished,
                AlbumId = dto.AlbumId
            };

            await unitOfWork.TrackRepository.AddAsync(track, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);

            return Result<Guid>.Success(track.Id);
        }
        catch
        {
            await SafeDeleteAsync(audioPath);
            throw;
        }
    }

    public async Task<Result<List<AlbumOptionDto>>> GetAlbumOptionsAsync(CancellationToken cancellationToken = default)
    {
        var albums = await unitOfWork.AlbumRepository.GetAllAsync(cancellationToken);

        return Result<List<AlbumOptionDto>>.Success(albums
            .OrderBy(a => a.TitleFa)
            .Select(a => new AlbumOptionDto { Id = a.Id, Title = $"{a.TitleFa} ({a.Title})" })
            .ToList());
    }

    public async Task<Result<List<TrackListItemDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var tracks = await unitOfWork.TrackRepository.GetAllWithAlbumAsync(cancellationToken);

        return Result<List<TrackListItemDto>>.Success(tracks.Select(t => new TrackListItemDto
        {
            Id = t.Id,
            Slug = t.Slug,
            Title = t.Title,
            TitleFa = t.TitleFa,
            TrackNumber = (short)t.TrackNumber,
            Duration = FormatDuration(t.AudioDuration),
            FileSize = FormatSize(t.FileSizeBytes),
            IsPublished = t.IsPublished,
            PlayCount = t.PlayCount,
            AlbumId = t.AlbumId,
            AlbumTitle = t.Album.TitleFa
        }).ToList());
    }

    public async Task<Result> DeleteTrackAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var track = await unitOfWork.TrackRepository.GetByIdAsync(id, cancellationToken);
        if (track is null)
            return Result.Failure("ترک موردنظر یافت نشد", ErrorType.NotFound);

        var audioPath = track.AudioFilePath;

        unitOfWork.TrackRepository.Remove(track);
        await unitOfWork.CompleteAsync(cancellationToken);
        try
        {
            await ftpFileStorage.DeleteFileAsync(audioPath, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Track {TrackId} deleted but audio file {Path} could not be removed from FTP", id, audioPath);
        }

        return Result.Success();
    }

    public async Task<Result<UpdateTrackDto>> GetForEditAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var track = await unitOfWork.TrackRepository.GetByIdAsync(id, cancellationToken);
        if (track is null)
            return Result<UpdateTrackDto>.Failure("ترک موردنظر یافت نشد", ErrorType.NotFound);

        return Result<UpdateTrackDto>.Success(new UpdateTrackDto
        {
            Id = track.Id,
            AlbumId = track.AlbumId,
            Slug = track.Slug,
            Title = track.Title,
            TitleFa = track.TitleFa,
            Lyrics = track.Lyrics,
            TrackNumber = (short)track.TrackNumber,
            IsPublished = track.IsPublished
        });
    }

    public async Task<Result> UpdateTrackAsync(UpdateTrackDto dto, CancellationToken cancellationToken = default)
    {
        var track = await unitOfWork.TrackRepository.GetByIdAsync(dto.Id, cancellationToken);
        if (track is null)
            return Result.Failure("ترک موردنظر یافت نشد", ErrorType.NotFound);

        if (await unitOfWork.TrackRepository.SlugExistsForOtherAsync(dto.Slug, dto.Id, cancellationToken))
            return Result.Failure("این اسلاگ قبلاً ثبت شده است", ErrorType.Conflict);

        if (await unitOfWork.TrackRepository.TrackNumberExistsForOtherAsync(dto.AlbumId, dto.TrackNumber, dto.Id, cancellationToken))
            return Result.Failure("این شماره ترک در آلبوم انتخابی وجود دارد", ErrorType.Conflict);

        string? newPath = null;
        TimeSpan? newDuration = null;
        long? newSize = null;
        var oldPath = track.AudioFilePath;

        if (dto.AudioFile is { Length: > 0 })
        {
            var file = dto.AudioFile;

            if (file.Length > MaxAudioBytes)
                return Result.Failure("حجم فایل نباید بیشتر از 50 مگابایت باشد", ErrorType.Validation);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                return Result.Failure("فقط فرمت های wav,mp3,m4a مجاز است", ErrorType.Validation);

            await using var stream = file.OpenReadStream();
            if (!await AudioSignatureValidator.IsValidAudioAsync(stream, ext, cancellationToken))
                return Result.Failure("محتوای فایل با فرمت صوتی معتبر مطابقت ندارد", ErrorType.Validation);

            newDuration = metadataReader.GetDuration(stream, file.FileName);

            var fileName = $"{Guid.NewGuid():N}{ext}";
            newPath = await ftpFileStorage.UploadFileAsync(stream, fileName, "tracks", cancellationToken);
            newSize = file.Length;
        }

        track.AlbumId = dto.AlbumId;
        track.Slug = dto.Slug;
        track.Title = dto.Title;
        track.TitleFa = dto.TitleFa;
        track.Lyrics = dto.Lyrics;
        track.TrackNumber = dto.TrackNumber;
        track.IsPublished = dto.IsPublished;

        if (newPath is not null)
        {
            track.AudioFilePath = newPath;
            track.AudioDuration = newDuration;
            track.FileSizeBytes = newSize!.Value;
        }

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (newPath is not null)
                await SafeDeleteAsync(newPath);
            return Result.Failure("ترک توسط کاربر دیگری تغییر کرده است. صفحه را دوباره باز کنید", ErrorType.Conflict);
        }
        catch
        {
            if (newPath is not null)
                await SafeDeleteAsync(newPath);
            throw;
        }

        if (newPath is not null && !string.IsNullOrEmpty(oldPath))
            await SafeDeleteAsync(oldPath);

        return Result.Success();
    }

    private async Task SafeDeleteAsync(string path)
    {
        try
        {
            await ftpFileStorage.DeleteFileAsync(path, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not delete audio file {Path} from FTP", path);
        }
    }

    public async Task<Result<TrackDownloadDto>> GetDownloadInfoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var track = await unitOfWork.TrackRepository.GetPublishedWithAlbumArtistAsync(id, cancellationToken);
        if (track is null || string.IsNullOrWhiteSpace(track.AudioFilePath))
            return Result<TrackDownloadDto>.Failure("ترک موردنظر یافت نشد", ErrorType.NotFound, ErrorCodes.TrackNotFound);

        var artist = track.Album.Artist;
        return Result<TrackDownloadDto>.Success(new TrackDownloadDto(
            track.Title,
            string.IsNullOrWhiteSpace(artist.NameFa) ? artist.Name : artist.NameFa,
            string.IsNullOrWhiteSpace(track.Album.TitleFa) ? track.Album.Title : track.Album.TitleFa,
            track.TrackNumber, track.Album.ReleaseDate.Year,
            track.AudioFilePath, track.Album.CoverImagePath, track.Lyrics));
    }

    private static string? FormatDuration(TimeSpan? duration) =>
        duration is null ? null : $"{(int)duration.Value.TotalMinutes}:{duration.Value.Seconds:D2}";

    private static string FormatSize(long bytes) =>
        bytes >= 1024 * 1024
            ? $"{bytes / 1024d / 1024d:0.#} MB"
            : $"{bytes / 1024d:0.#} KB";
}
