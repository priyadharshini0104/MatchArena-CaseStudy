namespace MatchArena.Strategy
{
    public sealed class RankedStrategy : MatchmakingStrategy
    {
        public override int BaseSkillBand => 75;
        public override int WideningStepPerInterval => 25;
    }
}
