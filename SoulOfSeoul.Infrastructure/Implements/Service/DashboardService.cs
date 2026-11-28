using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SoulOfSeoul.Application.Common;
using SoulOfSeoul.Application.Common.Errors;
using SoulOfSeoul.Application.Common.Results;
using SoulOfSeoul.Application.DTOs.Dashboard;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Domain.Emuns;
using SoulOfSeoul.Infrastructure.AppContext;

namespace SoulOfSeoul.Infrastructure.Implements.Service
{
    public sealed class DashboardService : IDashboardService
    {
        private const string CacheKey = "dashboard:stats";
        private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

        private const string StorageCacheKey = "dashboard:storage";
        private static readonly TimeSpan StorageCacheTtl = TimeSpan.FromMinutes(5);
        private const long CapacityBytes = 5120L * 1024 * 1024;

        private readonly SoulOfSeoulContext _db;
        private readonly IMemoryCache _cache;
        private readonly IFtpFileStorageService _storageService;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(
            SoulOfSeoulContext db,
            IMemoryCache cache,
            IFtpFileStorageService storageService,
            ILogger<DashboardService> logger)
        {
            _db = db;
            _cache = cache;
            _storageService = storageService;
            _logger = logger;
        }

        public async Task<Result<DashboardStatsDto>> GetStatsAsync(CancellationToken ct = default)
        {
            if (_cache.TryGetValue(CacheKey, out DashboardStatsDto? cached) && cached is not null)
                return Result<DashboardStatsDto>.Success(cached);

            try
            {
                var now = DateTime.UtcNow;
                var (fromUtc, toUtc) = TehranTime.TodayRangeUtc();

                var stats = new DashboardStatsDto
                {
                    TotalUsers = await _db.Users.CountAsync(ct),
                    ActiveUsers = await _db.Users.CountAsync(u => u.IsEmailVerified, ct),
                    NewUsersToday = await _db.Users.CountAsync(
                                        u => u.CreatedAt >= fromUtc && u.CreatedAt < toUtc, ct),

                    TotalStories = await _db.Stories.CountAsync(ct),
                    ActiveStories = await _db.Stories.CountAsync(
                                        s => s.IsActive && s.ExpiresAt > now, ct),
                    ExpiredStories = await _db.Stories.CountAsync(s => s.ExpiresAt <= now, ct),

                    TotalContacts = await _db.Contacts.CountAsync(ct),
                    NewContacts = await _db.Contacts.CountAsync(
                                        c => c.Status == ContactMessageStatus.New, ct),
                    ReadContacts = await _db.Contacts.CountAsync(
                                        c => c.Status == ContactMessageStatus.Read, ct),
                    RepliedContacts = await _db.Contacts.CountAsync(
                                        c => c.Status == ContactMessageStatus.Replied, ct),
                    TodayViews = 0,
                    GeneratedAtUtc = now
                };

                _cache.Set(CacheKey, stats, CacheTtl);
                return Result<DashboardStatsDto>.Success(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load dashboard statistics");
                return Result<DashboardStatsDto>.Failure(
                    "خطا در دریافت آمار داشبورد",
                    ErrorType.Internal,
                    ErrorCodes.InternalError);
            }
        }

        public async Task<Result<StorageInfoDto>> GetStorageInfoAsync(CancellationToken ct = default)
        {
            if (_cache.TryGetValue(StorageCacheKey, out StorageInfoDto? cached) && cached is not null)
                return Result<StorageInfoDto>.Success(cached);

            try
            {
                var used = await _storageService.GetUsedBytesAsync(ct);
                var percent = Math.Round(used * 100d / CapacityBytes, 2);

                _logger.LogInformation("FTP storage: {Used} of {Cap} bytes ({Percent}%)",
                    used, CapacityBytes, percent);

                var dto = new StorageInfoDto(used, CapacityBytes, percent);
                _cache.Set(StorageCacheKey, dto, StorageCacheTtl);
                return Result<StorageInfoDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "محاسبه فضای FTP ناموفق بود");
                return Result<StorageInfoDto>.Failure(
                    "خطا در محاسبه فضای ذخیره‌سازی",
                    ErrorType.Internal,
                    ErrorCodes.InternalError);
            }
        }

        public Result InvalidateCache()
        {
            _cache.Remove(CacheKey);
            _cache.Remove(StorageCacheKey);
            return Result.Success();
        }
    }
}
