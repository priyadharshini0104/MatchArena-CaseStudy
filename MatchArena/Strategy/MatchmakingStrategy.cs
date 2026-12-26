using MatchArena.Entity;
namespace MatchArena.Strategy
{
    public abstract class MatchmakingStrategy
    {
        public abstract int BaseSkillBand { get; }
        public abstract int WideningStepPerInterval { get; }
        public int GetEffectiveBand(TimeSpan waitTime, int wideningIntervals)
            => BaseSkillBand + Math.Max(0, wideningIntervals) * WideningStepPerInterval;
        public List<MatchmakingQueue> FindCompatibleGroup(
            MatchmakingQueue anchor, IEnumerable<MatchmakingQueue> candidates,
            int groupSize, TimeSpan waitTime, int wideningIntervals)
        {
            int band = GetEffectiveBand(waitTime, wideningIntervals);
            return candidates
                .Where(c => c.Region == anchor.Region && c.Status == "Waiting" &&
                             Math.Abs(c.SkillRating - anchor.SkillRating) <= band)
                .OrderBy(c => Math.Abs(c.SkillRating - anchor.SkillRating))
                .Take(groupSize).ToList();
        }
    }
}
