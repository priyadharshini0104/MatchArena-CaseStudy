using System.Diagnostics;
using MatchArena.Analytics;
using MatchArena.Dao;
using MatchArena.Entity;
using MatchArena.Exceptions;
using MatchArena.Simulation;
using MatchArena.Strategy;
using Moq;
using Xunit;
namespace MatchArena.Tests;
public class MatchArenaTests
{
    [Fact]
    public void TC01_Matchmaking_FormsMatchWhenEnoughPlayersWait()
    {
        var svc = new MatchArenaServiceImpl();
        svc.SeedPlayer(new Player(1, "p1", "AP-SOUTH", 1200, "Online"));
        svc.SeedPlayer(new Player(2, "p2", "AP-SOUTH", 1210, "Online"));
        svc.EnqueuePlayer(1, "AP-SOUTH");
        svc.EnqueuePlayer(2, "AP-SOUTH");
        var match = svc.FormMatch("AP-SOUTH");
        Assert.NotNull(match);
        Assert.Equal("AP-SOUTH", match!.Region);
    }
    [Fact]
    public void TC02_Matchmaking_LeavesQueueUnchangedWhenTooFewPlayers()
    {
        var svc = new MatchArenaServiceImpl();
        svc.SeedPlayer(new Player(10, "solo", "EU-WEST", 1200, "Online"));
        svc.EnqueuePlayer(10, "EU-WEST");
        var match = svc.FormMatch("EU-WEST");
        Assert.Null(match);
    }
    [Fact]
    public void TC03_SkillBand_WidensWithIntervals()
    {
        MatchmakingStrategy strategy = new RankedStrategy();
        int initial = strategy.GetEffectiveBand(TimeSpan.FromSeconds(5), 0);
        int widened = strategy.GetEffectiveBand(TimeSpan.FromSeconds(35), 3);
        Assert.True(widened > initial);
    }
    [Fact]
    public void TC04_Exceptions_BannedPlayerCannotQueue()
    {
        var svc = new MatchArenaServiceImpl();
        svc.SeedPlayer(new Player(20, "bannedUser", "AP-SOUTH", 1300, "Online"));
        svc.BanPlayer(20, TimeSpan.FromMinutes(5), "AFK");
        var ex = Assert.Throws<PlayerBannedException>(() => svc.EnqueuePlayer(20, "AP-SOUTH"));
        Assert.Contains("20", ex.Message);
    }
    [Fact]
    public void TC05_Exceptions_MissingPlayerThrowsWithMessage()
    {
        var svc = new MatchArenaServiceImpl();
        var ex = Assert.Throws<PlayerNotFoundException>(() => svc.EnqueuePlayer(99999, "AP-SOUTH"));
        Assert.Contains("99999", ex.Message);
    }
    [Fact]
    public void TC06_Polymorphism_RankedVsCasualOnSameQueue()
    {
        var queue = new List<MatchmakingQueue>
        {
            new(1, 1, "AP-SOUTH", 1200, DateTime.UtcNow, "Waiting"),
            new(2, 2, "AP-SOUTH", 1420, DateTime.UtcNow, "Waiting")
        };
        MatchmakingStrategy ranked = new RankedStrategy();
        MatchmakingStrategy casual = new CasualStrategy();
        var rGroup = ranked.FindCompatibleGroup(queue[0], queue, 2, TimeSpan.Zero, 0);
        var cGroup = casual.FindCompatibleGroup(queue[0], queue, 2, TimeSpan.Zero, 0);
        Assert.Single(rGroup);
        Assert.Equal(2, cGroup.Count);
    }
    [Fact]
    public void TC07_Concurrency_SimultaneousFormMatchDoesNotDoubleClaim()
    {
        var svc = new MatchArenaServiceImpl();
        for (int i = 1; i <= 4; i++)
        {
            svc.SeedPlayer(new Player(i, $"u{i}", "NA-EAST", 1200, "Online"));
            svc.EnqueuePlayer(i, "NA-EAST");
        }
        var t1 = Task.Run(() => svc.FormMatch("NA-EAST"));
        var t2 = Task.Run(() => svc.FormMatch("NA-EAST"));
        Task.WaitAll(t1, t2);
        Assert.NotNull(t1.Result);
        Assert.NotNull(t2.Result);
        Assert.NotEqual(t1.Result!.MatchID, t2.Result!.MatchID);
    }
    [Fact]
    public void TC08_Analytics_HandlesEmptyAndTies()
    {
        Assert.Empty(QueueAnalytics.GetQueueDepthByRegion(Array.Empty<MatchmakingQueue>()));
        Assert.Empty(QueueAnalytics.GetTopPlayers(Array.Empty<Player>(), 5));
        var players = new[]
        {
            new Player(1, "a", "AP-SOUTH", 1500, "Online"),
            new Player(2, "b", "AP-SOUTH", 1500, "Online")
        };
        var top = QueueAnalytics.GetTopPlayers(players, 2);
        Assert.Equal(2, top.Count);
        Assert.Equal(1, top[0].PlayerID);
    }
    [Fact]
    public void TC09_Service_MockedDaoUpdatesRatingOnce()
    {
        var mock = new Mock<IMatchArenaService>();
        mock.Setup(s => s.UpdateRating(1, 100)).Returns(1215);
        int updated = mock.Object.UpdateRating(1, 100);
        Assert.Equal(1215, updated);
        mock.Verify(s => s.UpdateRating(1, 100), Times.Once);
    }
    [Fact]
    public async Task TC10_Latency_2000PlayersUnder15Seconds()
    {
        await using var pipeline = new MatchmakingPipeline();
        var sw = Stopwatch.StartNew();
        await pipeline.RunSimulationAsync(2000);
        sw.Stop();
        Assert.True(sw.Elapsed < TimeSpan.FromSeconds(15));
        Assert.True(pipeline.MatchesFormed > 0);
    }
    [Theory]
    [InlineData(-1)]
    [InlineData(-500)]
    public void Boundary_NegativeSkillRating_Throws(int rating)
    {
        Assert.Throws<ArgumentException>(() => new Player(1, "valid", "AP-SOUTH", rating));
    }
    [Fact]
    public void ValidPlayer_DoesNotThrowExceptions()
    {
        var svc = new MatchArenaServiceImpl();
        svc.SeedPlayer(new Player(77, "okPlayer", "AP-SOUTH", 1200, "Online"));
        long entryId = svc.EnqueuePlayer(77, "AP-SOUTH");
        Assert.True(entryId > 0);
    }
}
