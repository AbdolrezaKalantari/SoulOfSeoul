using Microsoft.Extensions.Logging;

namespace SoulOfSeoul.Infrastructure.Logging
{
    public class InMemoryLoggerProvider(InMemoryLogStore store) : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName) => new InMemoryLogger(categoryName, store);
        public void Dispose() { }

        private sealed class InMemoryLogger(string category, InMemoryLogStore store) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel level) => level >= LogLevel.Information;

            public void Log<TState>(LogLevel level, EventId id, TState state, Exception? ex,
                Func<TState, Exception?, string> formatter)
            {
                if (!IsEnabled(level)) return;
                var msg = formatter(state, ex);
                if (ex is not null) msg += " | " + ex.GetType().Name + ": " + ex.Message;
                store.Add(new LogEntry(DateTime.UtcNow, level, category, msg));
            }
        }
    }
}
