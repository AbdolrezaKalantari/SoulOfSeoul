namespace SoulOfSeoul.Application.Common
{
    public static class TehranTime
    {
        private static readonly TimeZoneInfo Zone = ResolveZone();

        private static TimeZoneInfo ResolveZone()
        {
            foreach (var id in new[] { "Iran Standard Time", "Asia/Tehran" })
            {
                try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
                catch (TimeZoneNotFoundException) { }
                catch (InvalidTimeZoneException) { }
            }
            return TimeZoneInfo.Utc;
        }

        /// <summary>بازهی «امروز» به وقت تهران، به UTC (شروع شامل، پایان غیرشامل).</summary>
        public static (DateTime FromUtc, DateTime ToUtc) TodayRangeUtc()
        {
            var nowLocal = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone);
            var startLocal = DateTime.SpecifyKind(nowLocal.Date, DateTimeKind.Unspecified);

            return (
                TimeZoneInfo.ConvertTimeToUtc(startLocal, Zone),
                TimeZoneInfo.ConvertTimeToUtc(startLocal.AddDays(1), Zone));
        }
    }
}
