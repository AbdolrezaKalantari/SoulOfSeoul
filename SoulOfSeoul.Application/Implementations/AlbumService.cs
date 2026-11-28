using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SoulOfSeoul.Application.DTOs.Album;
using SoulOfSeoul.Application.DTOs.Artist;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Domain.Emuns;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;

namespace SoulOfSeoul.Application.Implementations;

public sealed class AlbumService(IUnitOfWork unitOfWork, ILogger<AlbumService> logger, IImageProcessingService imageProcessing, IMemoryCache cacheService, IFtpFileStorageService ftpFileStorage) : IAlbumService
{
    private const string CoverFolder = "albums/covers";
    private const long MaxCoverSizeBytes = 5 * 1024 * 1024;
    public const string PublishedAlbumsCacheKey = "albums:published";
    private static readonly TimeSpan PublishedAlbumsCacheTtl = TimeSpan.FromMinutes(10);

    public async Task<Result<Guid>> AddAlbumAsync(AddAlbumDto dto, CancellationToken cancellationToken = default)
    {
        var cover = dto.CoverFile;
        if (cover is null || cover.Length == 0)
            return Result<Guid>.Failure("تصویر کاور را وارد کنید", ErrorType.Validation);

        if (cover.Length > MaxCoverSizeBytes)
            return Result<Guid>.Failure("حجم تصویر کاور نباید بیشتر از ۵ مگابایت باشد", ErrorType.Validation);

        if (!imageProcessing.IsImage(cover.FileName))
            return Result<Guid>.Failure("فرمت تصویر کاور معتبر نیست", ErrorType.Validation);

        var slug = SlugHelper.GenerateSlug(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Title : dto.Slug);
        if (string.IsNullOrEmpty(slug))
            return Result<Guid>.Failure("امکان ساخت اسلاگ معتبر وجود ندارد؛ اسلاگ را دستی وارد کنید", ErrorType.Validation);

        if (await unitOfWork.ArtistRepository.GetByIdAsync(dto.ArtistId, cancellationToken) is null)
            return Result<Guid>.Failure("هنرمند موردنظر یافت نشد", ErrorType.NotFound);

        if (await unitOfWork.AlbumRepository.SlugExistsAsync(slug, cancellationToken))
            return Result<Guid>.Failure("آلبومی با این اسلاگ قبلاً ثبت شده است", ErrorType.Conflict);

        string? uploadedUrl = null;
        try
        {
            await using var input = cover.OpenReadStream();
            await using var webp = await imageProcessing.ConvertToWebpAsync(
                input, quality: 75, maxWidth: 1000, maxHeight: 1000, crop: true,
                cancellationToken: cancellationToken);

            if (webp.CanSeek) webp.Position = 0;

            var fileName = $"{slug}-{Guid.NewGuid():N}.webp";
            uploadedUrl = await ftpFileStorage.UploadFileAsync(webp, fileName, CoverFolder, cancellationToken);

            var album = new Album
            {
                Id = Guid.NewGuid(),
                Slug = slug,
                Title = dto.Title.Trim(),
                TitleFa = dto.TitleFa.Trim(),
                Description = dto.Description?.Trim() ?? string.Empty,
                CoverImagePath = uploadedUrl,
                ReleaseDate = dto.ReleaseDate,
                Type = dto.Type,
                IsPublished = dto.IsPublished,
                ArtistId = dto.ArtistId,
                CreatedAt = DateTime.UtcNow
            };

            await unitOfWork.AlbumRepository.AddAsync(album, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            cacheService.Remove(PublishedAlbumsCacheKey);
            cacheService.Remove(HomeService.HomePageCacheKey);
            return Result<Guid>.Success(album.Id);
        }
        catch (OperationCanceledException)
        {
            await CleanupAsync(uploadedUrl);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to add album {Slug} for artist {ArtistId}", slug, dto.ArtistId);
            await CleanupAsync(uploadedUrl);
            return Result<Guid>.Failure("خطا در ثبت آلبوم. لطفاً دوباره تلاش کنید", ErrorType.Unexpected);
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var album = await unitOfWork.AlbumRepository.GetByIdAsync(id, cancellationToken);
        if (album is null)
        {
            return Result.Failure("آلبوم مورد نظر یافت نشد!", ErrorType.NotFound, ErrorCodes.AlbumNotFound);
        }
        if (await unitOfWork.AlbumRepository.HasTracksAsync(id, cancellationToken))
        {
            return Result.Failure("این آلبوم دارای ترک است . ابتدا آنها رو حذف یا منتقل کنید", ErrorType.Conflict, ErrorCodes.Conflict);
        }
        var coverPath = album.CoverImagePath;
        try
        {
            unitOfWork.AlbumRepository.Remove(album);
            await unitOfWork.CompleteAsync(cancellationToken);
            cacheService.Remove(PublishedAlbumsCacheKey);
            cacheService.Remove(HomeService.HomePageCacheKey);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete album {AlbumId}", id);
            return Result.Failure("خطا در حذف آلبوم ، لطفا دوباره تلاش کنید", ErrorType.Unexpected, ErrorCodes.Unexpected);
        }
        if (!string.IsNullOrEmpty(coverPath))
            await CleanupAsync(coverPath);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<AlbumListItemDto>>> GetAllForAdminAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var albums = await unitOfWork.AlbumRepository.GetAllAsync(cancellationToken);

            IReadOnlyList<AlbumListItemDto> items = albums
         .Select(a => new AlbumListItemDto
         {
             Id = a.Id,
             Title = a.Title,
             TitleFa = a.TitleFa,
             Slug = a.Slug ?? string.Empty,
             CoverImagePath = a.CoverImagePath,
             ReleaseDate = a.ReleaseDate,
             Type = a.Type,
             IsPublished = a.IsPublished,
             ArtistId = a.ArtistId,
             ArtistName = a.Artist?.Name ?? string.Empty,
             CreatedAt = a.CreatedAt
         })
         .ToList();
            return Result<IReadOnlyList<AlbumListItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load albums list");
            return Result<IReadOnlyList<AlbumListItemDto>>.Failure(
                "خطا در دریافت لیست آلبوم‌ها", ErrorType.Unexpected);
        }
    }

    public async Task<Result<AlbumEditDetailsDto>> GetForEditAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var album = await unitOfWork.AlbumRepository.GetByIdNoTrackingAsync(id, cancellationToken);
        if (album is null)
            return Result<AlbumEditDetailsDto>.Failure("آلبوم مورد نظر یافت نشد", ErrorType.NotFound);

        return Result<AlbumEditDetailsDto>.Success(new AlbumEditDetailsDto
        {
            Id = album.Id,
            Title = album.Title,
            TitleFa = album.TitleFa,
            Slug = album.Slug ?? string.Empty,
            Description = album.Description,
            ReleaseDate = album.ReleaseDate,
            Type = album.Type,
            IsPublished = album.IsPublished,
            ArtistId = album.ArtistId,
            CoverImagePath = album.CoverImagePath
        });
    }

    public async Task<Result> UpdateAsync(EditAlbumDto dto, CancellationToken cancellationToken = default)
    {
        var album = await unitOfWork.AlbumRepository.GetByIdAsync(dto.Id, cancellationToken);
        if (album is null)
            return Result.Failure("آلبوم مورد نظر یافت نشد", ErrorType.NotFound, ErrorCodes.NotFound);

        if (dto.CoverFile is { Length: > 0 })
        {
            if (dto.CoverFile.Length > MaxCoverSizeBytes)
                return Result.Failure("حجم تصویر کاور نباید بیشتر از ۵ مگابایت باشد", ErrorType.Validation);
            if (!imageProcessing.IsImage(dto.CoverFile.FileName))
                return Result.Failure("فرمت تصویر کاور معتبر نیست", ErrorType.Validation);
        }
        var slug = string.IsNullOrWhiteSpace(dto.Slug)
              ? SlugHelper.GenerateSlug(dto.Title)
              : dto.Slug.Trim();
        if (string.IsNullOrWhiteSpace(slug))
            return Result.Failure("امکان ساخت اسلاگ معتبر وجود ندارد؛ اسلاگ را دستی وارد کنید", ErrorType.Validation);

        if (album.ArtistId != dto.ArtistId &&
            await unitOfWork.ArtistRepository.GetByIdAsync(dto.ArtistId, cancellationToken) is null)
            return Result.Failure("هنرمند موردنظر یافت نشد", ErrorType.NotFound);

        if (await unitOfWork.AlbumRepository.SlugExitstAsync(slug, dto.Id, cancellationToken))
            return Result.Failure("آلبومی با این اسلاگ قبلاً ثبت شده است", ErrorType.Conflict);

        var oldCoverPath = album.CoverImagePath;
        string? newCoverPath = null;

        try
        {
            if (dto.CoverFile is { Length: > 0 })
            {
                await using var input = dto.CoverFile.OpenReadStream();
                await using var webp = await imageProcessing.ConvertToWebpAsync(
                    input, 80, 1000, 1000, true, cancellationToken);
                var fileName = $"{Guid.NewGuid():N}.webp";
                newCoverPath = await ftpFileStorage.UploadFileAsync(webp, fileName, CoverFolder, cancellationToken);
                album.CoverImagePath = newCoverPath;
            }

            album.Title = dto.Title.Trim();
            album.TitleFa = (string.IsNullOrWhiteSpace(dto.TitleFa) ? null : dto.TitleFa.Trim())!;
            album.Slug = slug;
            album.Description = dto.Description!;
            album.ReleaseDate = dto.ReleaseDate;
            album.Type = dto.Type;
            album.IsPublished = dto.IsPublished;
            album.ArtistId = dto.ArtistId;

            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to update album {AlbumId}", dto.Id);
            if (newCoverPath is not null)
                await CleanupAsync(newCoverPath);
            return Result.Failure("خطا در ویرایش آلبوم. لطفاً دوباره تلاش کنید", ErrorType.Unexpected);
        }
        cacheService.Remove(PublishedAlbumsCacheKey);
        cacheService.Remove(HomeService.HomePageCacheKey);
        if (newCoverPath is not null && !string.IsNullOrWhiteSpace(oldCoverPath))
            await CleanupAsync(oldCoverPath);

        return Result.Success();
    }

    private async Task CleanupAsync(string? fileUrl)
    {
        if (string.IsNullOrEmpty(fileUrl)) return;
        try
        {
            await ftpFileStorage.DeleteFileAsync(fileUrl, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to cleanup uploaded file {Url}", fileUrl);
        }
    }

    public async Task<Result<AlbumListPageDto>> GetPublishedAlbumsAsync(CancellationToken cancellationToken = default)
    {
        var page = await cacheService.GetOrCreateAsync(PublishedAlbumsCacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = PublishedAlbumsCacheTtl;
            return await BuildPublishedAlbumsAsync(cancellationToken);
        }) ?? new AlbumListPageDto();

        return Result<AlbumListPageDto>.Success(page);
    }

    private async Task<AlbumListPageDto> BuildPublishedAlbumsAsync(CancellationToken cancellationToken)
    {
        var albums = await unitOfWork.AlbumRepository.GetPublishedWithArtistAsync(cancellationToken);

        var cards = albums
            .Select(a => new AlbumCardDto
            {
                Id = a.Id,
                Slug = a.Slug ?? string.Empty,
                Title = a.Title,
                TitleFa = a.TitleFa,
                CoverImagePath = a.CoverImagePath,
                ReleaseDate = a.ReleaseDate,
                ReleaseYear = a.ReleaseDate.Year,
                Type = a.Type,
                TypeTitle = GetTypeTitle(a.Type),
                ArtistId = a.ArtistId,
                ArtistSlug = a.Artist.Slug,
                ArtistName = a.Artist.Name,
                ArtistNameFa = a.Artist.NameFa
            })
            .ToList();

        var types = cards
            .Select(c => c.Type)
            .Distinct()
            .Select(t => new AlbumTypeFilterDto { Value = t, Title = GetTypeTitle(t) })
            .ToList();

        var years = cards
            .Select(c => c.ReleaseYear)
            .Distinct()
            .OrderByDescending(y => y)
            .ToList();

        return new AlbumListPageDto
        {
            Albums = cards,
            Types = types,
            Years = years
        };
    }

    private static string GetTypeTitle(AlbumType type) => type switch
    {
        AlbumType.MiniAlbum => "مینی‌آلبوم",
        AlbumType.FullAlbum => "آلبوم کامل",
        AlbumType.OST => "آلبوم سریال و فیلم",
        AlbumType.Repackage => "آلبوم ریپک ",
        AlbumType.ringtone => "آلبوم زنگخور ",
        AlbumType.SingleAlbum => "تک آلبوم ",

        _ => type.ToString()
    };

    public async Task<Result<AlbumDetailsDto>> GetAlbumDetailsAsync(string slug, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return Result<AlbumDetailsDto>.Failure("آلبوم مورد نظر یافت نشد", ErrorType.NotFound, ErrorCodes.AlbumNotFound);

        var album = await unitOfWork.AlbumRepository.GetPublishedBySlugAsync(slug.Trim().ToLowerInvariant(), cancellationToken);
        if (album is null)
            return Result<AlbumDetailsDto>.Failure("آلبوم مورد نظر یافت نشد", ErrorType.NotFound, ErrorCodes.AlbumNotFound);

        return Result<AlbumDetailsDto>.Success(new AlbumDetailsDto
        {
            Id = album.Id,
            Slug = album.Slug ?? string.Empty,
            Title = album.Title,
            TitleFa = album.TitleFa,
            Description = album.Description,
            CoverImagePath = album.CoverImagePath,
            ReleaseDate = album.ReleaseDate,
            ReleaseYear = album.ReleaseDate.Year,
            Type = album.Type,
            TypeTitle = GetTypeTitle(album.Type),

            Artist = new AlbumArtistDto
            {
                Id = album.Artist.Id,
                Slug = album.Artist.Slug,
                Name = album.Artist.Name,
                NameFa = album.Artist.NameFa,
                ImagePath = album.Artist.ProfileImagePath
            },

            Tracks = album.Tracks
                .Where(t => t.IsPublished)
                .OrderBy(t => t.TrackNumber)
                .Select(t => new AlbumTrackDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Number = (short)t.TrackNumber,
                    AudioUrl = t.AudioFilePath,
                    Duration = t.AudioDuration is { } d
                        ? (d.TotalHours >= 1 ? d.ToString(@"h\:mm\:ss") : d.ToString(@"m\:ss"))
                        : null,
                    Lyrics = t.Lyrics
                })
                .ToList()
        });
    }

    public async Task<Result<IReadOnlyList<ArtistAlbumDto>>> GetAlbumsByArtistIdAsync(Guid artistId, CancellationToken cancellationToken = default)
    {
        var albums = await unitOfWork.AlbumRepository.GetPublishedByArtistIdAsync(artistId, cancellationToken);

        return Result<IReadOnlyList<ArtistAlbumDto>>.Success(albums.Select(a => new ArtistAlbumDto
        {
            Id = a.Id,
            Slug = a.Slug ?? string.Empty,
            Title = a.Title,
            TitleFa = a.TitleFa,
            CoverImagePath = a.CoverImagePath,
            ReleaseYear = a.ReleaseDate.Year,
            Type = a.Type,
            TypeTitle = GetTypeTitle(a.Type)
        }).ToList());
    }
}
