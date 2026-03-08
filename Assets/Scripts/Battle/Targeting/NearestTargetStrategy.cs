using System.Collections.Generic;
using UnityEngine;

namespace ArmyClash.Battle.Targeting
{
    public struct NearestTargetStrategy : ITargetStrategy
    {
        public Unit FindTarget(Unit seeker, List<Unit> enemies)
        {
            Unit best = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < enemies.Count; i++)
            {
                Unit enemy = enemies[i];
                if (enemy.IsDead)
                {
                    continue;
                }

                float dist = Vector3.Distance(seeker.transform.position, enemy.transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = enemy;
                }
            }

            return best;
        }
    }
}
