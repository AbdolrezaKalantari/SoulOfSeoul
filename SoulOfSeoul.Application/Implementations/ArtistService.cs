using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SoulOfSeoul.Application.DTOs.Album;
using SoulOfSeoul.Application.DTOs.Artist;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Domain.Emuns;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;

namespace SoulOfSeoul.Application.Implementations;

public sealed class ArtistService(IUnitOfWork unitOfWork, IFtpFileStorageService storageService, IImageProcessingService imageProcessing,
        ILogger<ArtistService> logger, IMemoryCache cacheService) : IArtistService
{
    private const long MaxImageSize = 5 * 1024 * 1024;
    private static readonly string[] AllowedTypes = ["image/jpeg", "image/png", "image/webp"];
    public const string ActiveArtistsCacheKey = "artists:active-list";
    private static readonly TimeSpan ActiveArtistsCacheTtl = TimeSpan.FromMinutes(50);

    public async Task<Result<Guid>> CreateArtistAsync(CreateArtistDto dto, CancellationToken cancellationToken = default)
    {
        var rawSlug = !string.IsNullOrWhiteSpace(dto.Slug) ? dto.Slug : SlugHelper.GenerateSlug(dto.Name);
        var slug = rawSlug?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(slug))
            return Result<Guid>.Failure("اسلاگ معتبر نیست یا از روی نام قابل تولید نیست.", ErrorType.Validation, ErrorCodes.Validation);

        if (await unitOfWork.ArtistRepository.ExistsBySlugAsync(slug, cancellationToken))
            return Result<Guid>.Failure($"اسلاگ '{slug}' قبلاً ثبت شده است.", ErrorType.Conflict, ErrorCodes.Conflict);

        var profileImage = dto.ProfileImage;
        var coverImage = dto.CoverImage;
        if (profileImage is null || coverImage is null)
            return Result<Guid>.Failure("حجم تصویر ارسالی نامعتبر است (حداکثر ۵ مگابایت).", ErrorType.Validation, ErrorCodes.Validation);

        foreach (var file in new[] { profileImage, coverImage })
        {
            if (file.Length == 0 || file.Length > MaxImageSize)
                return Result<Guid>.Failure("حجم تصویر ارسالی نامعتبر است (حداکثر ۵ مگابایت).", ErrorType.Validation, ErrorCodes.Validation);

            if (!AllowedTypes.Contains(file.ContentType))
                return Result<Guid>.Failure("فرمت تصویر باید JPG، PNG یا WebP باشد.", ErrorType.Validation, ErrorCodes.Validation);
        }
        string? profileImagePath = null;
        string? coverImagePath = null;
        try
        {
            await using (var profileIn = profileImage.OpenReadStream())
            await using (var profileWebp = await imageProcessing.ConvertToWebpAsync(
                profileIn, quality: 75, maxWidth: 400, maxHeight: 400, crop: true, cancellationToken: cancellationToken))
            {
                var fileName = $"{Guid.NewGuid()}.webp";
                profileImagePath = await storageService.UploadFileAsync(profileWebp, fileName, "artists/profiles", cancellationToken);
            }
            await using (var coverIn = coverImage.OpenReadStream())
            await using (var coverWebp = await imageProcessing.ConvertToWebpAsync(
                coverIn, quality: 75, maxWidth: 2000, maxHeight: 750, crop: true, cancellationToken: cancellationToken))
            {
                var fileName = $"{Guid.NewGuid()}.webp";
                coverImagePath = await storageService.UploadFileAsync(coverWebp, fileName, "artists/covers", cancellationToken);
            }
            var artist = new Artist
            {
                Id = Guid.NewGuid(),
                Slug = slug,
                Name = dto.Name.Trim(),
                NativeName = dto.NativeName?.Trim() ?? string.Empty,
                NameFa = dto.NameFa?.Trim() ?? string.Empty,
                Bio = dto.Bio?.Trim() ?? string.Empty,
                ProfileImagePath = profileImagePath,
                CoverImagePath = coverImagePath,
                ArtistType = dto.ArtistType,
                Country = dto.Country?.Trim() ?? string.Empty,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                InstagramUrl = dto.Instagram ?? string.Empty,
                Youtube = dto.Youtube ?? string.Empty,
                Spotify = dto.Spotify ?? string.Empty,
                FollowersCount = dto.FollowersCount,
                CompanyName = dto.CompanyName?.Trim(),
                Debut = dto.Debut
            };
            await unitOfWork.ArtistRepository.AddAsync(artist, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            cacheService.Remove(ActiveArtistsCacheKey);
            return Result<Guid>.Success(artist.Id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Create artist failed for slug {Slug}", slug);
            await CleanupAsync(profileImagePath, coverImagePath);
            return Result<Guid>.Failure("ثبت هنرمند ناموفق بود. لطفاً دوباره تلاش کنید.", ErrorType.Unexpected, ErrorCodes.Unexpected);
        }
    }

    public async Task<Result<ArtistListDto>> GetArtistsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        try
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var (items, totalCount) = await unitOfWork.ArtistRepository.GetPagedAsync(page, pageSize, cancellationToken);

            var dto = new ArtistListDto
            {
                Items = items.Select(a => new ArtistListItemDto
                {
                    Id = a.Id,
                    Slug = a.Slug,
                    Name = a.Name,
                    NameFa = a.NameFa,
                    Country = a.Country,
                    ArtistType = a.ArtistType,
                    ProfileImagePath = a.ProfileImagePath,
                    FollowersCount = a.FollowersCount,
                    IsActive = a.IsActive,
                    CreatedAt = a.CreatedAt
                }).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            return Result<ArtistListDto>.Success(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Get artists list failed. Page {Page}, PageSize {PageSize}", page, pageSize);
            return Result<ArtistListDto>.Failure("دریافت لیست هنرمندان ناموفق بود. لطفاً دوباره تلاش کنید.", ErrorType.Unexpected, ErrorCodes.Unexpected);
        }
    }

    public async Task<Result<ArtistEditDto>> GetArtistForEditAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var artist = await unitOfWork.ArtistRepository.GetByIdAsync(id, cancellationToken);
            if (artist is null)
                return Result<ArtistEditDto>.Failure("هنرمند موردنظر پیدا نشد.", ErrorType.NotFound, ErrorCodes.NotFound);

            var dto = new ArtistEditDto
            {
                Id = artist.Id,
                Name = artist.Name,
                NativeName = artist.NativeName,
                NameFa = artist.NameFa,
                Slug = artist.Slug,
                Bio = artist.Bio,
                ArtistType = artist.ArtistType,
                Country = artist.Country,
                CompanyName = artist.CompanyName,
                Debut = artist.Debut,
                IsActive = artist.IsActive,
                Instagram = artist.InstagramUrl,
                Youtube = artist.Youtube,
                Spotify = artist.Spotify,
                FollowersCount = artist.FollowersCount,
                CurrentProfileImagePath = artist.ProfileImagePath,
                CurrentCoverImagePath = artist.CoverImagePath
            };

            return Result<ArtistEditDto>.Success(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Get artist for edit failed. Id {Id}", id);
            return Result<ArtistEditDto>.Failure("دریافت اطلاعات هنرمند ناموفق بود. لطفاً دوباره تلاش کنید.", ErrorType.Unexpected, ErrorCodes.Unexpected);
        }
    }

    public async Task<Result> UpdateArtistAsync(UpdateArtistDto dto, CancellationToken cancellationToken = default)
    {
        string? newProfilePath = null;
        string? newCoverPath = null;
        try
        {
            var artist = await unitOfWork.ArtistRepository.GetByIdAsync(dto.Id, cancellationToken);
            if (artist is null)
                return Result.Failure("هنرمند موردنظر پیدا نشد.", ErrorType.NotFound, ErrorCodes.NotFound);

            var slug = string.IsNullOrWhiteSpace(dto.Slug)
                ? artist.Slug
                : dto.Slug.Trim().ToLowerInvariant();

            if (slug != artist.Slug &&
                await unitOfWork.ArtistRepository.ExistsBySlugExceptAsync(slug, artist.Id, cancellationToken))
                return Result.Failure($"اسلاگ '{slug}' قبلاً ثبت شده است.", ErrorType.Conflict, ErrorCodes.Conflict);

            var imageError = ValidateOptionalImage(dto.ProfileImage) ?? ValidateOptionalImage(dto.CoverImage);
            if (imageError is not null)
                return Result.Failure(imageError, ErrorType.Validation, ErrorCodes.Validation);

            var oldProfilePath = artist.ProfileImagePath;
            var oldCoverPath = artist.CoverImagePath;

            if (dto.ProfileImage is { Length: > 0 })
                newProfilePath = await UploadImageAsync(dto.ProfileImage, "artists/profiles", 400, 400, cancellationToken);

            if (dto.CoverImage is { Length: > 0 })
                newCoverPath = await UploadImageAsync(dto.CoverImage, "artists/covers", 2000, 750, cancellationToken);

            artist.Slug = slug;
            artist.Name = dto.Name.Trim();
            artist.NativeName = dto.NativeName?.Trim() ?? string.Empty;
            artist.NameFa = dto.NameFa?.Trim() ?? string.Empty;
            artist.Bio = dto.Bio?.Trim() ?? string.Empty;
            artist.ArtistType = dto.ArtistType;
            artist.Country = dto.Country?.Trim() ?? string.Empty;
            artist.CompanyName = dto.CompanyName?.Trim();
            artist.Debut = dto.Debut;
            artist.IsActive = dto.IsActive;
            artist.InstagramUrl = dto.Instagram?.Trim() ?? string.Empty;
            artist.Youtube = dto.Youtube?.Trim() ?? string.Empty;
            artist.Spotify = dto.Spotify?.Trim() ?? string.Empty;
            artist.FollowersCount = dto.FollowersCount;

            if (newProfilePath is not null) artist.ProfileImagePath = newProfilePath;
            if (newCoverPath is not null) artist.CoverImagePath = newCoverPath;

            await unitOfWork.CompleteAsync(cancellationToken);

            if (newProfilePath is not null) await CleanupAsync(oldProfilePath);
            if (newCoverPath is not null) await CleanupAsync(oldCoverPath);
            cacheService.Remove(ActiveArtistsCacheKey);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Update artist failed. Id {Id}", dto.Id);
            await CleanupAsync(newProfilePath, newCoverPath);
            return Result.Failure("ویرایش هنرمند ناموفق بود. لطفاً دوباره تلاش کنید.", ErrorType.Unexpected, ErrorCodes.Unexpected);
        }
    }

    public async Task<Result<DeleteArtistOutcome>> DeleteArtistAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var artist = await unitOfWork.ArtistRepository.GetByIdAsync(id, cancellationToken);
            if (artist is null)
                return Result<DeleteArtistOutcome>.Failure("هنرمند موردنظر پیدا نشد.", ErrorType.NotFound, ErrorCodes.NotFound);

            if (await unitOfWork.ArtistRepository.HasAlbumsAsync(id, cancellationToken))
            {
                if (artist.IsActive)
                {
                    artist.IsActive = false;
                    await unitOfWork.CompleteAsync(cancellationToken);
                }
                return Result<DeleteArtistOutcome>.Success(DeleteArtistOutcome.Deactivated);
            }

            var profilePath = artist.ProfileImagePath;
            var coverPath = artist.CoverImagePath;

            unitOfWork.ArtistRepository.Remove(artist);
            await unitOfWork.CompleteAsync(cancellationToken);

            await CleanupAsync(profilePath, coverPath);

            return Result<DeleteArtistOutcome>.Success(DeleteArtistOutcome.Deleted);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Delete artist failed. Id {Id}", id);
            return Result<DeleteArtistOutcome>.Failure("حذف هنرمند ناموفق بود. لطفاً دوباره تلاش کنید.", ErrorType.Unexpected, ErrorCodes.Unexpected);
        }
    }

    public async Task<Result<ArtistListPageDto>> GetActiveArtistsAsync(CancellationToken cancellationToken = default)
    {
        var page = await cacheService.GetOrCreateAsync(ActiveArtistsCacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = ActiveArtistsCacheTtl;
            return await BuildActiveArtistsAsync(cancellationToken);
        }) ?? new ArtistListPageDto();

        return Result<ArtistListPageDto>.Success(page);
    }

    private async Task<ArtistListPageDto> BuildActiveArtistsAsync(CancellationToken cancellationToken)
    {
        var artists = await unitOfWork.ArtistRepository.GetAllAsync(cancellationToken);

        var cards = artists
            .Where(a => a.IsActive)
            .Select(a => new ArtistCardDto
            {
                Id = a.Id,
                Slug = a.Slug,
                Name = a.Name,
                NameFa = a.NameFa,
                NativeName = a.NativeName,
                ArtistType = a.ArtistType,
                ArtistTypeTitle = GetTypeTitle(a.ArtistType),
                Country = a.Country,
                CompanyName = a.CompanyName,
                CoverImagePath = a.CoverImagePath,
                FollowersCount = a.FollowersCount,
                CreatedAt = a.CreatedAt
            })
            .ToList();

        var types = cards
            .Select(c => c.ArtistType)
            .Distinct()
            .Select(t => new ArtistTypeFilterDto { Value = t, Title = GetTypeTitle(t) })
            .ToList();

        var countries = cards
            .Where(c => !string.IsNullOrWhiteSpace(c.Country))
            .Select(c => c.Country!)
            .Distinct()
            .Order()
            .ToList();

        return new ArtistListPageDto
        {
            Artists = cards,
            Types = types,
            Countries = countries
        };
    }

    private static string GetTypeTitle(ArtistType type) => type switch
    {
        ArtistType.SoloArtist => "سولو",
        ArtistType.Group => "گروه",
        ArtistType.Band => "بند",
        ArtistType.Orchestra => "ارکست",
        ArtistType.Unknown => "سایر",
        _ => type.ToString()
    };

    public async Task<Result<ArtistDetailsDto>> GetDetailsBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var artist = await unitOfWork.ArtistRepository.GetBySlug(slug, cancellationToken);
        if (artist is null)
            return Result<ArtistDetailsDto>.Failure("مشخصات هنرمند یافت نشد ", ErrorType.NotFound, ErrorCodes.NotFound);
        var dto = new ArtistDetailsDto(artist.Id, artist.Name, artist.NameFa, artist.NativeName, artist.Slug, artist.Bio
            , artist.ProfileImagePath, artist.CoverImagePath, artist.ArtistType, artist.Country, artist.InstagramUrl, artist.Youtube,
            artist.Spotify, artist.FollowersCount, artist.CompanyName, artist.Debut);

        return Result<ArtistDetailsDto>.Success(dto);

    }

    public async Task<Result<IReadOnlyList<ArtistOptionDto>>> GetArtistOptionsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var artists = await unitOfWork.ArtistRepository.GetAllAsync(cancellationToken);

            IReadOnlyList<ArtistOptionDto> options = artists
                .Select(a => new ArtistOptionDto { Id = a.Id, Name = a.Name })
                .ToList();

            return Result<IReadOnlyList<ArtistOptionDto>>.Success(options);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Failed to load artist options");
            return Result<IReadOnlyList<ArtistOptionDto>>.Failure(
                "خطا در دریافت لیست هنرمندان", ErrorType.Unexpected);
        }
    }

    private async Task CleanupAsync(params string?[] paths)
    {
        foreach (var path in paths.Where(p => !string.IsNullOrEmpty(p)))
        {
            try { await storageService.DeleteFileAsync(path!, CancellationToken.None); }
            catch (Exception ex) { logger.LogWarning(ex, "Cleanup failed for {Path}", path); }
        }
    }
    private static string? ValidateOptionalImage(IFormFile? file)
    {
        if (file is null || file.Length == 0) return null;

        if (file.Length > MaxImageSize)
            return "حجم تصویر ارسالی نامعتبر است (حداکثر ۵ مگابایت).";

        if (!AllowedTypes.Contains(file.ContentType))
            return "فرمت تصویر باید JPG، PNG یا WebP باشد.";

        return null;
    }

    private async Task<string> UploadImageAsync(IFormFile file, string folder, int maxWidth, int maxHeight, CancellationToken cancellationToken = default)
    {
        await using var input = file.OpenReadStream();
        await using var webp = await imageProcessing.ConvertToWebpAsync(input, quality: 78, maxWidth: maxWidth, maxHeight: maxHeight, true, cancellationToken: cancellationToken);

        return await storageService.UploadFileAsync(webp, $"{Guid.NewGuid()}.webp", folder, cancellationToken);
    }
}
