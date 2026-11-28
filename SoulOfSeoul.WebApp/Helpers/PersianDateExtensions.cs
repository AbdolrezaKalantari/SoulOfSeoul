using System.Globalization;

namespace SoulOfSeoul.WebApp.Helpers
{
    public static class PersianDateExtensions
    {
        private static readonly PersianCalendar Calendar = new();
        public static string ToShamsi(this DateTime date, bool withTime = false)
        {
            var local = date.Kind == DateTimeKind.Local ? date : DateTime.SpecifyKind(date, DateTimeKind.Utc).ToLocalTime();

            var shamsi = $"{Calendar.GetYear(local):0000}/{Calendar.GetMonth(local):00}/{Calendar.GetDayOfMonth(local):00}";

            return withTime ? $"{shamsi} {local:HH:mm}" : shamsi;
        }
        public static string ToShamsi(this DateTime? date, bool withTime = false, string empty = "-")
            => date.HasValue ? date.Value.ToShamsi(withTime) : empty;
    }
}
