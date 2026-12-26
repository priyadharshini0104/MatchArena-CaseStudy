namespace MatchArena.Entity
{
    public class MatchmakingQueue
    {
        private long _queueEntryId; private int _playerId; private string _region = string.Empty;
        private int _skillRating; private DateTime _joinedAt; private string _status = "Waiting";
        public MatchmakingQueue() { }
        public MatchmakingQueue(long queueEntryId, int playerId, string region, int skillRating, DateTime joinedAt, string status = "Waiting")
        { QueueEntryID = queueEntryId; PlayerID = playerId; Region = region; SkillRating = skillRating; JoinedAt = joinedAt; Status = status; }
        public long QueueEntryID { get => _queueEntryId; set => _queueEntryId = value; }
        public int PlayerID { get => _playerId; set => _playerId = value; }
        public string Region { get => _region; set => _region = value; }
        public int SkillRating { get => _skillRating; set => _skillRating = value; }
        public DateTime JoinedAt { get => _joinedAt; set => _joinedAt = value; }
        public string Status { get => _status; set => _status = value; }
    }
}
