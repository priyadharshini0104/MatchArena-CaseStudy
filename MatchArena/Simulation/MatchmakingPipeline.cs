using System.Threading.Channels;
using MatchArena.Entity;
namespace MatchArena.Simulation
{
    public sealed class MatchmakingPipeline : IAsyncDisposable
    {
        private readonly Channel<MatchmakingQueue> _channel = Channel.CreateBounded<MatchmakingQueue>(
            new BoundedChannelOptions(4096) { FullMode = BoundedChannelFullMode.Wait });
        private readonly string[] _regions = ["AP-SOUTH", "EU-WEST", "NA-EAST", "SA-EAST", "AP-EAST"];
        private int _wideningIntervals;
        private int _matchesFormed;
        public int WideningIntervals => Volatile.Read(ref _wideningIntervals);
        public int MatchesFormed => Volatile.Read(ref _matchesFormed);
        public async Task RunSimulationAsync(int playerCount, CancellationToken cancellationToken = default)
        {
            var producers = Enumerable.Range(1, playerCount).Select(async i =>
            {
                var region = _regions[i % _regions.Length];
                var entry = new MatchmakingQueue(i, 1000 + i, region, 1000 + (i % 500), DateTime.UtcNow, "Waiting");
                await _channel.Writer.WriteAsync(entry, cancellationToken);
            });
            var sweepTimer = new PeriodicTimer(TimeSpan.FromMilliseconds(200));
            var sweepTask = Task.Run(async () =>
            {
                try
                {
                    while (await sweepTimer.WaitForNextTickAsync(cancellationToken))
                        Interlocked.Increment(ref _wideningIntervals);
                }
                catch (OperationCanceledException) { }
            }, cancellationToken);
            var consumerTask = Task.Run(async () =>
            {
                var buckets = new Dictionary<string, List<MatchmakingQueue>>();
                await foreach (var item in _channel.Reader.ReadAllAsync(cancellationToken))
                {
                    if (!buckets.TryGetValue(item.Region, out var list))
                        buckets[item.Region] = list = new List<MatchmakingQueue>();
                    list.Add(item);
                    if (list.Count >= 2)
                    {
                        list.Clear();
                        Interlocked.Increment(ref _matchesFormed);
                        var fanOut = Enumerable.Range(0, 2).Select(_ => Task.CompletedTask);
                        await Task.WhenAll(fanOut);
                    }
                }
            }, cancellationToken);
            await Task.WhenAll(producers);
            _channel.Writer.Complete();
            await consumerTask;
            sweepTimer.Dispose();
            try { await sweepTask; } catch (OperationCanceledException) { }
        }
        public async Task<Dictionary<string, int>> AggregateRegionsAsync(IEnumerable<MatchmakingQueue> entries)
        {
            var snapshot = entries.ToList();
            var tasks = _regions.Select(region => Task.Run(() =>
                (region, count: snapshot.Count(e => e.Region == region && e.Status == "Waiting"))));
            var results = await Task.WhenAll(tasks);
            return results.ToDictionary(r => r.region, r => r.count);
        }
        public ValueTask DisposeAsync()
        {
            _channel.Writer.TryComplete();
            return ValueTask.CompletedTask;
        }
    }
}
