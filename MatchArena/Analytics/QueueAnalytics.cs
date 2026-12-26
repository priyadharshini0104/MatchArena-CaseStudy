using MatchArena.Entity;
namespace MatchArena.Analytics
{
    public static class QueueAnalytics
    {
        public static List<Player> GetPlayersByStatus(IEnumerable<Player>? players, string status)
        {
            if (players is null || string.IsNullOrWhiteSpace(status)) return new List<Player>();
            return players.Where(p => string.Equals(p.Status, status, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        public static Dictionary<string, int> GetQueueDepthByRegion(IEnumerable<MatchmakingQueue>? entries)
        {
            if (entries is null) return new Dictionary<string, int>();
            return entries
                .Where(e => string.Equals(e.Status, "Waiting", StringComparison.OrdinalIgnoreCase))
                .GroupBy(e => e.Region)
                .ToDictionary(g => g.Key, g => g.Count());
        }
        public static List<MatchmakingQueue> GetLongWaitingPlayers(
            IEnumerable<MatchmakingQueue>? entries, DateTime now, TimeSpan threshold)
        {
            if (entries is null) return new List<MatchmakingQueue>();
            return entries
                .Where(e => string.Equals(e.Status, "Waiting", StringComparison.OrdinalIgnoreCase) && (now - e.JoinedAt) >= threshold)
                .ToList();
        }
        public static List<Player> GetTopPlayers(IEnumerable<Player>? players, int topN)
        {
            if (players is null || topN <= 0) return new List<Player>();
            return players
                .OrderByDescending(p => p.SkillRating)
                .ThenBy(p => p.PlayerID)
                .Take(topN)
                .ToList();
        }
    }
}
