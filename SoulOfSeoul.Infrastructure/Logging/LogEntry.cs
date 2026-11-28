using Microsoft.Extensions.Logging;

namespace SoulOfSeoul.Infrastructure.Logging
{
    public record LogEntry(DateTime TimeUtc, LogLevel Level, string Category, string Message);
}
