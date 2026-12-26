namespace MatchArena.Strategy
{
    public sealed class CasualStrategy : MatchmakingStrategy
    {
        public override int BaseSkillBand => 250;
        public override int WideningStepPerInterval => 100;
    }
}
