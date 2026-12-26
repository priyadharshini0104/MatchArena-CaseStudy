namespace MatchArena.Exceptions
{
    public class PlayerBannedException : Exception
    {
        public PlayerBannedException() { }
        public PlayerBannedException(string message) : base(message) { }
        public PlayerBannedException(string message, Exception innerException) : base(message, innerException) { }
    }
}
