using MatchArena.Entity;
namespace MatchArena.Dao
{
    public interface IMatchArenaService
    {
        long EnqueuePlayer(int playerId, string region);
        bool DequeuePlayer(long queueEntryId);
        Matche? FormMatch(string region);
        MatchResult SubmitMatchResult(int matchId, int winningTeam);
        int UpdateRating(int playerId, int matchId);
        List<LeaderboardEntry> GetLeaderboardSnapshot(string region, int topN);
        void BanPlayer(int playerId, TimeSpan duration, string reason);
        void UnbanPlayer(int playerId);
    }
}
