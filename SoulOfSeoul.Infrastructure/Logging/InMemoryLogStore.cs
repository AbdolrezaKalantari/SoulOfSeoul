using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace SoulOfSeoul.Infrastructure.Logging
{
    public class InMemoryLogStore
    {
        private const int Capacity = 200;
        private readonly ConcurrentQueue<LogEntry> _items = new();

        public void Add(LogEntry e)
        {
            _items.Enqueue(e);
            while (_items.Count > Capacity) _items.TryDequeue(out _);
        }

        public IReadOnlyList<LogEntry> GetLatest(int take = 20, LogLevel min = LogLevel.Information) =>
            _items.Where(x => x.Level >= min).Reverse().Take(take).ToList();
    }
}
