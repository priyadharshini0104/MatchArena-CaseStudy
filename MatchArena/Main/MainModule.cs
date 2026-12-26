using System.Diagnostics;
using MatchArena.Dao;
using MatchArena.Entity;
using MatchArena.Exceptions;
using MatchArena.Simulation;
namespace MatchArena.Main
{
    public static class MainModule
    {
        public static async Task RunAsync()
        {
            var service = new MatchArenaServiceImpl();
            service.SeedPlayer(new Player(1, "Priya", "AP-SOUTH", 1250, "Online"));
            service.SeedPlayer(new Player(2, "Arun", "AP-SOUTH", 1265, "Online"));
            await using var pipeline = new MatchmakingPipeline();
            var sw = Stopwatch.StartNew();
            await pipeline.RunSimulationAsync(200);
            sw.Stop();
            while (true)
            {
                var snap = service.GetLeaderboardSnapshot("AP-SOUTH", 10);
                Console.Clear();
                Console.WriteLine("=== MatchArena Live Dashboard ===");
                Console.WriteLine($"Matches Formed (sim): {pipeline.MatchesFormed} | Latency (200 sim): {sw.Elapsed.TotalSeconds:F2}s");
                Console.WriteLine($"Top Leaderboard Entries: {snap.Count}");
                Console.WriteLine("1. Enqueue Player   2. Ban Player   3. Unban Player   4. Refresh   0. Exit");
                Console.Write("Choice: ");
                var choice = Console.ReadLine()?.Trim();
                try
                {
                    if (choice == "0") break;
                    if (choice == "1")
                    {
                        Console.Write("PlayerId: ");
                        int pid = int.Parse(Console.ReadLine() ?? "0");
                        long qid = service.EnqueuePlayer(pid, "AP-SOUTH");
                        Console.WriteLine($"Queued EntryID: {qid}");
                    }
                    else if (choice == "2")
                    {
                        Console.Write("PlayerId: ");
                        int pid = int.Parse(Console.ReadLine() ?? "0");
                        service.BanPlayer(pid, TimeSpan.FromMinutes(10), "Manual ban");
                        Console.WriteLine("Player banned.");
                    }
                    else if (choice == "3")
                    {
                        Console.Write("PlayerId: ");
                        int pid = int.Parse(Console.ReadLine() ?? "0");
                        service.UnbanPlayer(pid);
                        Console.WriteLine("Player unbanned.");
                    }
                }
                catch (Exception ex) when (ex is PlayerNotFoundException or PlayerBannedException or FormatException)
                {
                    Console.WriteLine($"Handled: {ex.Message}");
                }
                if (choice is "1" or "2" or "3")
                {
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
            }
        }
    }
}
