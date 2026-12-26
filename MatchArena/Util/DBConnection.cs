using Microsoft.Data.SqlClient;
namespace MatchArena.Util
{
    public static class DBConnection
    {
        private static SqlConnection? _connection;
        public static SqlConnection? Connection
        {
            get => _connection;
            private set => _connection = value;
        }
        public static SqlConnection GetConnection()
        {
            if (_connection is null || _connection.State == System.Data.ConnectionState.Closed)
            {
                string connString = PropertyUtil.GetPropertyString();
                _connection = new SqlConnection(connString);
            }
            return _connection;
        }
    }
}
