using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SoulOfSeoul.Application.DTOs.Contact;
using SoulOfSeoul.Application.DTOs.Story;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;

namespace SoulOfSeoul.Application.Implementations;

public sealed class StoryService(
    IUnitOfWork unitOfWork,
    IImageProcessingService imageProcessing,
    IFtpFileStorageService storageService,
    ILogger<StoryService> logger,
    IMemoryCache cache) : IStoryService
{
    private const string ActiveCacheKey = "stories:active";
    private const int DefaultTake = 10;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromHours(6);
    private static readonly TimeSpan MinCacheTtl = TimeSpan.FromSeconds(30);
    private static readonly SemaphoreSlim CacheLock = new(1, 1);

    public async Task<Result> CreateStoryAsync(CreateStoryDto dto, CancellationToken cancellationToken = default)
    {
        var title = dto.Title?.Trim() ?? string.Empty;
        var description = dto.Description?.Trim();

        if (string.IsNullOrWhiteSpace(title))
            return Result.Failure("عنوان الزامی است.", ErrorType.Validation, ErrorCodes.Validation);

        var validationError = StoryFileValidator.Validate(dto);
        if (validationError is not null)
            return Result.Failure(validationError, ErrorType.Validation, ErrorCodes.Validation);

        if (dto.IsVideo)
        {
            var videoExt = Path.GetExtension(dto.ContentFile!.FileName);
            await using var checkStream = dto.ContentFile.OpenReadStream();

            if (!await FileSignatureValidator.IsValidVideoAsync(checkStream, videoExt, cancellationToken))
                return Result.Failure("فایل ویدیو معتبر یا سالم نیست.", ErrorType.Validation, ErrorCodes.Validation);
        }

        string? coverUrl = null, contentUrl = null;

        try
        {
            await using (var raw = dto.CoverFile!.OpenReadStream())
            await using (var webp = await imageProcessing.ConvertToWebpAsync(raw, 78, maxWidth: 250, maxHeight: 250, crop: true, cancellationToken))
                coverUrl = await storageService.UploadFileAsync(webp, $"{Guid.NewGuid():N}.webp", "stories/cover", cancellationToken);

            if (!dto.IsVideo)
            {
                await using var raw = dto.ContentFile!.OpenReadStream();
                await using var webp = await imageProcessing.ConvertToWebpAsync(raw, 84, maxWidth: 1080, maxHeight: 1920, crop: true, cancellationToken);
                contentUrl = await storageService.UploadFileAsync(webp, $"{Guid.NewGuid():N}.webp", "stories/content", cancellationToken);
            }
            else
            {
                var ext = Path.GetExtension(dto.ContentFile!.FileName).ToLowerInvariant();
                await using var stream = dto.ContentFile.OpenReadStream();
                contentUrl = await storageService.UploadFileAsync(stream, $"{Guid.NewGuid():N}{ext}", "stories/content", cancellationToken);
            }

            await unitOfWork.StoryRepository.CreateAsync(new Story
            {
                Title = title,
                Description = description ?? string.Empty,
                CoverUrl = coverUrl!,
                ContentUrl = contentUrl!,
                IsVideo = dto.IsVideo,
                IsActive = dto.IsActive,
            }, cancellationToken);

            await unitOfWork.CompleteAsync(cancellationToken);
            InvalidateCache();
            return Result.Success();
        }
        catch (Exception ex) when (ex is UnknownImageFormatException or InvalidImageContentException)
        {
            await CleanupAsync(coverUrl, contentUrl);
            return Result.Failure("فایل تصویر معتبر نیست یا خراب است.", ErrorType.Validation, ErrorCodes.Validation);
        }
        catch
        {
            await CleanupAsync(coverUrl, contentUrl);
            throw;
        }
    }

    public async Task<Result> DeleteStoryAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var story = await unitOfWork.StoryRepository.GetByIdAsync(id, cancellationToken);
        if (story is null)
            return Result.Failure("استوری یافت نشد", ErrorType.NotFound, ErrorCodes.StoryNotFound);

        var coverUrl = story.CoverUrl;
        var contentUrl = story.ContentUrl;

        unitOfWork.StoryRepository.Delete(story);
        await unitOfWork.CompleteAsync(cancellationToken);
        InvalidateCache();

        await TryDeleteFileAsync(coverUrl);
        await TryDeleteFileAsync(contentUrl);

        return Result.Success();
    }

    public async Task<Result<List<StoryListItemDto>>> GetActiveStoriesAsync(int take = DefaultTake, CancellationToken cancellationToken = default)
    {
        var key = CacheKey(take);

        if (cache.TryGetValue(key, out List<StoryListItemDto>? cached) && cached is not null)
            return Result<List<StoryListItemDto>>.Success(cached);

        await CacheLock.WaitAsync(cancellationToken);
        try
        {
            if (cache.TryGetValue(key, out cached) && cached is not null)
                return Result<List<StoryListItemDto>>.Success(cached);

            var stories = await unitOfWork.StoryRepository.GetActiveAsync(take, cancellationToken);
            var items = stories.Select(s => new StoryListItemDto
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                CoverUrl = s.CoverUrl,
                ContentUrl = s.ContentUrl,
                IsVideo = s.IsVideo,
            }).ToList();
            var ttl = CacheTtl;
            if (stories.Count > 0)
            {
                var nearest = stories.Min(s => s.ExpiresAt) - DateTime.UtcNow;
                if (nearest < ttl) ttl = nearest;
            }
            if (ttl < MinCacheTtl) ttl = MinCacheTtl;

            cache.Set(key, items, new MemoryCacheEntryOptions().SetAbsoluteExpiration(ttl));
            return Result<List<StoryListItemDto>>.Success(items);
        }
        finally
        {
            CacheLock.Release();
        }
    }

    public async Task<Result<PagedResult<StoryAdminListItemDto>>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, total) = await unitOfWork.StoryRepository.GetPagedAsync(page, pageSize, cancellationToken);
        var now = DateTime.UtcNow;

        var dtos = items.Select(s => new StoryAdminListItemDto
        {
            Id = s.Id,
            Title = s.Title,
            CoverUrl = s.CoverUrl,
            ContentUrl = s.ContentUrl,
            IsVideo = s.IsVideo,
            IsActive = s.IsActive,
            CreatedAt = s.CreatedAt,
            ExpiresAt = s.ExpiresAt,
            IsExpired = s.ExpiresAt <= now
        }).ToList();

        return Result<PagedResult<StoryAdminListItemDto>>.Success(
            new PagedResult<StoryAdminListItemDto>(dtos, total, page, pageSize));
    }

    private static string CacheKey(int take) => $"{ActiveCacheKey}:{take}";

    private void InvalidateCache() => cache.Remove(CacheKey(DefaultTake));

    private async Task CleanupAsync(string? coverUrl, string? contentUrl)
    {
        if (coverUrl is not null) await storageService.DeleteFileAsync(coverUrl, CancellationToken.None);
        if (contentUrl is not null) await storageService.DeleteFileAsync(contentUrl, CancellationToken.None);
    }

    private async Task TryDeleteFileAsync(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;
        try
        {
            await storageService.DeleteFileAsync(url, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to delete story file {Url}", url);
        }
    }
}
