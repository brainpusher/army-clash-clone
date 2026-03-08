using System.Collections.Generic;

namespace ArmyClash.Battle.Targeting
{
    public interface ITargetStrategy
    {
        Unit FindTarget(Unit seeker, List<Unit> enemies);
    }
}
