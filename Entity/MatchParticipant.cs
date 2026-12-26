namespace MatchArena.Entity
{
    public class MatchParticipant
    {
        private int _participantId; private int _matchId; private int _playerId; private int _team;
        public MatchParticipant() { }
        public MatchParticipant(int participantId, int matchId, int playerId, int team)
        { ParticipantID = participantId; MatchID = matchId; PlayerID = playerId; Team = team; }
        public int ParticipantID { get => _participantId; set => _participantId = value; }
        public int MatchID { get => _matchId; set => _matchId = value; }
        public int PlayerID { get => _playerId; set => _playerId = value; }
        public int Team { get => _team; set => _team = value; }
    }
}
