using System.Collections.Generic;

namespace ArmyClash.Battle.Targeting
{
    public struct StrongestTargetStrategy : ITargetStrategy
    {
        public Unit FindTarget(Unit seeker, List<Unit> enemies)
        {
            Unit best = null;
            float bestHp = float.MinValue;

            for (int i = 0; i < enemies.Count; i++)
            {
                Unit enemy = enemies[i];
                if (enemy.IsDead)
                {
                    continue;
                }

                if (enemy.CurrentHp > bestHp)
                {
                    bestHp = enemy.CurrentHp;
                    best = enemy;
                }
            }

            return best;
        }
    }
}
