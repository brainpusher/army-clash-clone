using System.Collections.Generic;
using ArmyClash.Battle.Targeting;

namespace ArmyClash.Battle
{
    public struct TargetAssigner
    {
        public void AssignAll(
            List<Unit> army, List<Unit> enemies, ITargetStrategy strategy)
        {
            for (int i = 0; i < army.Count; i++)
            {
                Unit unit = army[i];
                if (!unit.IsDead)
                {
                    unit.SetTarget(strategy.FindTarget(unit, enemies));
                }
            }
        }

        public void Reassign(
            List<Unit> army, List<Unit> enemies, ITargetStrategy strategy)
        {
            for (int i = 0; i < army.Count; i++)
            {
                Unit unit = army[i];
                if (unit.NeedsTarget())
                {
                    unit.SetTarget(strategy.FindTarget(unit, enemies));
                }
            }
        }
    }
}
