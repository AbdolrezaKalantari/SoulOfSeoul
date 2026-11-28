using SoulOfSeoul.Application.DTOs.Dashboard;

namespace SoulOfSeoul.Application.Interfaces;

public interface IDashboardService
{
    Task<Result<DashboardStatsDto>> GetStatsAsync(CancellationToken cancellationToken = default);
    Task<Result<StorageInfoDto>> GetStorageInfoAsync(CancellationToken cancellationToken = default);
    Result InvalidateCache();
}
