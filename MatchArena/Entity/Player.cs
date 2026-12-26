namespace MatchArena.Entity
{
    public class Player
    {
        private int _playerId;
        private string _username = string.Empty;
        private string _region = string.Empty;
        private int _skillRating = 1000;
        private string _status = "Offline";
        public Player() { }
        public Player(int playerId, string username, string region, int skillRating = 1000, string status = "Offline")
        {
            PlayerID = playerId; Username = username; Region = region; SkillRating = skillRating; Status = status;
        }
        public int PlayerID { get => _playerId; set => _playerId = value; }
        public string Username { get => _username; set => _username = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Username required") : value.Trim(); }
        public string Region { get => _region; set => _region = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Region required") : value.Trim(); }
        public int SkillRating { get => _skillRating; set => _skillRating = value < 0 ? throw new ArgumentException("SkillRating cannot be negative") : value; }
        public string Status { get => _status; set => _status = string.IsNullOrWhiteSpace(value) ? "Offline" : value.Trim(); }
    }
}
