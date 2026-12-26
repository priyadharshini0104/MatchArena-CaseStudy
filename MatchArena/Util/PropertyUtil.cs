using System.Text.Json;
namespace MatchArena.Util
{
    public static class PropertyUtil
    {
        public static string GetPropertyString(string path = "appsettings.json")
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Settings file not found: {path}");
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                cs.TryGetProperty("MatchArenaDB", out var conn) &&
                !string.IsNullOrWhiteSpace(conn.GetString()))
            {
                return conn.GetString()!;
            }
            throw new InvalidOperationException("ConnectionStrings:MatchArenaDB is missing in appsettings.json.");
        }
    }
}
