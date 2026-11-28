using Microsoft.Extensions.Logging;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Domain.Interfaces;

namespace SoulOfSeoul.Application.Implementations;

public sealed class MaintenanceJobs(IUnitOfWork unitOfWork, IFtpFileStorageService storageService, ILogger<MaintenanceJobs> logger) : IMaintenanceJobs
{
    private const int BatchSize = 100;

    public async Task<Result> DeleteExpiredStoriesAsync()
    {
        var cutoff = DateTime.UtcNow;
        var total = 0;

        var batch = await unitOfWork.StoryRepository.GetExpiredAsync(cutoff, BatchSize);

        while (batch.Count > 0)
        {
            var ids = batch.Select(x => x.Id).ToList();

            var deleted = await unitOfWork.StoryRepository.DeleteByIdsAsync(ids);
            if (deleted == 0) break;
            total += deleted;

            foreach (var s in batch)
            {
                await TryDeleteFileAsync(s.CoverUrl);
                await TryDeleteFileAsync(s.ContentUrl);
            }

            batch = await unitOfWork.StoryRepository.GetExpiredAsync(cutoff, BatchSize);
        }

        logger.LogInformation("Deleted {Count} expired stories", total);
        return Result.Success();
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
            logger.LogWarning(ex, "Failed to delete file {Url}", url);
        }
    }
}
