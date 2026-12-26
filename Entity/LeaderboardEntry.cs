namespace MatchArena.Entity
{
    public class LeaderboardEntry
    {
        private int _entryId; private int _playerId; private int _skillRating; private DateTime _updatedAt;
        public LeaderboardEntry() { }
        public LeaderboardEntry(int entryId, int playerId, int skillRating, DateTime updatedAt)
        { EntryID = entryId; PlayerID = playerId; SkillRating = skillRating; UpdatedAt = updatedAt; }
        public int EntryID { get => _entryId; set => _entryId = value; }
        public int PlayerID { get => _playerId; set => _playerId = value; }
        public int SkillRating { get => _skillRating; set => _skillRating = value; }
        public DateTime UpdatedAt { get => _updatedAt; set => _updatedAt = value; }
    }
}
