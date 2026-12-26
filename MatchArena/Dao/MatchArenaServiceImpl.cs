using System.Collections.Concurrent;
using MatchArena.Entity;
using MatchArena.Exceptions;
namespace MatchArena.Dao
{
    public class MatchArenaServiceImpl : IMatchArenaService
    {
        private readonly ConcurrentDictionary<int, Player> _players = new();
        private readonly ConcurrentDictionary<long, MatchmakingQueue> _queue = new();
        private readonly ConcurrentDictionary<int, DateTime> _bans = new();
        private readonly ConcurrentDictionary<int, Matche> _matches = new();
        private readonly List<MatchResult> _results = new();
        private readonly List<LeaderboardEntry> _leaderboard = new();
        private readonly object _lock = new();
        private long _queueSeq = 1;
        private int _matchSeq = 1;
        private int _resultSeq = 1;
        private int _entrySeq = 1;
        public void SeedPlayer(Player player) => _players[player.PlayerID] = player;
        public long EnqueuePlayer(int playerId, string region)
        {
            if (!_players.TryGetValue(playerId, out var player))
                throw new PlayerNotFoundException($"Player {playerId} does not exist.");
            if (_bans.TryGetValue(playerId, out var until) && until > DateTime.UtcNow)
                throw new PlayerBannedException($"Player {playerId} is banned until {until:u}.");
            long entryId = Interlocked.Increment(ref _queueSeq);
            var entry = new MatchmakingQueue(entryId, playerId, region, player.SkillRating, DateTime.UtcNow, "Waiting");
            _queue[entryId] = entry;
            return entryId;
        }
        public bool DequeuePlayer(long queueEntryId)
        {
            if (!_queue.TryGetValue(queueEntryId, out var entry)) return false;
            entry.Status = "Cancelled";
            return _queue.TryRemove(queueEntryId, out _);
        }
        public Matche? FormMatch(string region)
        {
            lock (_lock)
            {
                var candidates = _queue.Values
                    .Where(q => q.Region == region && q.Status == "Waiting")
                    .OrderBy(q => q.QueueEntryID)
                    .Take(2)
                    .ToList();
                if (candidates.Count < 2) return null;
                foreach (var c in candidates)
                {
                    c.Status = "Matched";
                    _queue.TryRemove(c.QueueEntryID, out _);
                }
                int matchId = Interlocked.Increment(ref _matchSeq);
                var match = new Matche(matchId, region, DateTime.UtcNow, "InProgress");
                _matches[matchId] = match;
                return match;
            }
        }
        public MatchResult SubmitMatchResult(int matchId, int winningTeam)
        {
            if (!_matches.TryGetValue(matchId, out var match))
                throw new InvalidOperationException($"Match {matchId} not found.");
            match.Status = "Completed";
            var result = new MatchResult(Interlocked.Increment(ref _resultSeq), matchId, winningTeam, DateTime.UtcNow);
            lock (_lock) { _results.Add(result); }
            return result;
        }
        public int UpdateRating(int playerId, int matchId)
        {
            if (!_players.TryGetValue(playerId, out var player))
                throw new PlayerNotFoundException($"Player {playerId} does not exist.");
            player.SkillRating = Math.Max(0, player.SkillRating + 15);
            lock (_lock)
            {
                _leaderboard.Add(new LeaderboardEntry(Interlocked.Increment(ref _entrySeq), playerId, player.SkillRating, DateTime.UtcNow));
            }
            return player.SkillRating;
        }
        public List<LeaderboardEntry> GetLeaderboardSnapshot(string region, int topN)
        {
            lock (_lock)
            {
                return _leaderboard
                    .OrderByDescending(e => e.SkillRating)
                    .ThenByDescending(e => e.UpdatedAt)
                    .Take(Math.Max(0, topN))
                    .ToList();
            }
        }
        public void BanPlayer(int playerId, TimeSpan duration, string reason)
        {
            if (!_players.ContainsKey(playerId))
                throw new PlayerNotFoundException($"Player {playerId} does not exist.");
            _bans[playerId] = DateTime.UtcNow.Add(duration);
        }
        public void UnbanPlayer(int playerId)
        {
            if (!_players.ContainsKey(playerId))
                throw new PlayerNotFoundException($"Player {playerId} does not exist.");
            _bans.TryRemove(playerId, out _);
        }
    }
}
