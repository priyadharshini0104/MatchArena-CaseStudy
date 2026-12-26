using MatchArena.Entity;
using MatchArena.Strategy;
namespace MatchArena.Demo
{
    public static class Sprint2Demo
    {
        public static void Run()
        {
            var queue = new List<MatchmakingQueue>
            {
                new(1, 101, "AP-SOUTH", 1200, DateTime.UtcNow.AddSeconds(-5)),
                new(2, 102, "AP-SOUTH", 1260, DateTime.UtcNow.AddSeconds(-4)),
                new(3, 103, "AP-SOUTH", 1420, DateTime.UtcNow.AddSeconds(-3)),
                new(4, 104, "AP-SOUTH", 1480, DateTime.UtcNow.AddSeconds(-2))
            };
            MatchmakingStrategy strategy = new RankedStrategy();
            var rankedGroup = strategy.FindCompatibleGroup(queue[0], queue, 2, TimeSpan.FromSeconds(5), 0);
            Console.WriteLine($"Ranked count: {rankedGroup.Count}");
            strategy = new CasualStrategy();
            var casualGroup = strategy.FindCompatibleGroup(queue[0], queue, 4, TimeSpan.FromSeconds(5), 0);
            Console.WriteLine($"Casual count: {casualGroup.Count}");
            try { _ = new Player(999, "", "AP-SOUTH", -10); }
            catch (ArgumentException ex) { Console.WriteLine($"Validation caught: {ex.Message}"); }
        }
    }
}
