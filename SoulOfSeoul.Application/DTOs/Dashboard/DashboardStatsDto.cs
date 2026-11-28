namespace SoulOfSeoul.Application.DTOs.Dashboard
{
    public sealed class DashboardStatsDto
    {
        // خلاصه کلی
        public int TotalUsers { get; set; }
        public int TotalStories { get; set; }
        public int TotalContacts { get; set; }
        public int TodayViews { get; set; }          // فعلاً همیشه 0 — تا وقتی جدول بازدید ساخته شود

        // کاربران
        public int ActiveUsers { get; set; }
        public int NewUsersToday { get; set; }

        // استوریها
        public int ActiveStories { get; set; }
        public int ExpiredStories { get; set; }

        // پیامها
        public int NewContacts { get; set; }
        public int ReadContacts { get; set; }
        public int RepliedContacts { get; set; }

        // سیستم
        public int StoragePercent { get; set; }      // فعلاً 0 — منبعش را بعداً وصل میکنیم
        public DateTime GeneratedAtUtc { get; set; }
    }

    public sealed record StorageInfoDto(long UsedBytes, long CapacityBytes, double Percent);
}
