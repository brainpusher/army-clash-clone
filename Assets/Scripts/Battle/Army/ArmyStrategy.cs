using ArmyClash.Battle.Formations;
using ArmyClash.Battle.Targeting;

namespace ArmyClash.Battle
{
    public struct ArmyStrategy
    {
        public FormationType Formation;
        public TargetPriority TargetPriority;
        public ITargetStrategy TargetStrategy;

        public static ArmyStrategy Default => new()
        {
            Formation = FormationType.Grid,
            TargetPriority = TargetPriority.Nearest,
            TargetStrategy = new NearestTargetStrategy()
        };

        public void SetFormation(FormationType type)
        {
            Formation = type;
        }

        public void SetTargetPriority(TargetPriority priority)
        {
            TargetPriority = priority;
            TargetStrategy = TargetStrategyFactory.Create(priority);
        }
    }
}
