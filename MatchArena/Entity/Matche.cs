namespace MatchArena.Entity
{
    public class Matche
    {
        private int _matchId; private string _region = string.Empty; private DateTime _formedAt; private string _status = "InProgress";
        public Matche() { }
        public Matche(int matchId, string region, DateTime formedAt, string status = "InProgress")
        { MatchID = matchId; Region = region; FormedAt = formedAt; Status = status; }
        public int MatchID { get => _matchId; set => _matchId = value; }
        public string Region { get => _region; set => _region = value; }
        public DateTime FormedAt { get => _formedAt; set => _formedAt = value; }
        public string Status { get => _status; set => _status = value; }
    }
}
