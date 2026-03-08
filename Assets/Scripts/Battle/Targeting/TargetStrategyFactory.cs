namespace ArmyClash.Battle.Targeting
{
    public static class TargetStrategyFactory
    {
        public static ITargetStrategy Create(TargetPriority priority)
        {
            return priority switch
            {
                TargetPriority.Weakest => new WeakestTargetStrategy(),
                TargetPriority.Strongest => new StrongestTargetStrategy(),
                _ => new NearestTargetStrategy()
            };
        }
    }
}
