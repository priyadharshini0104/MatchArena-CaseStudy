namespace MatchArena.Entity
{
    public class MatchResult
    {
        private int _resultId; private int _matchId; private int _winningTeam; private DateTime _recordedAt;
        public MatchResult() { }
        public MatchResult(int resultId, int matchId, int winningTeam, DateTime recordedAt)
        { ResultID = resultId; MatchID = matchId; WinningTeam = winningTeam; RecordedAt = recordedAt; }
        public int ResultID { get => _resultId; set => _resultId = value; }
        public int MatchID { get => _matchId; set => _matchId = value; }
        public int WinningTeam { get => _winningTeam; set => _winningTeam = value; }
        public DateTime RecordedAt { get => _recordedAt; set => _recordedAt = value; }
    }
}
