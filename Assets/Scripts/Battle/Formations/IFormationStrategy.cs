using UnityEngine;

namespace ArmyClash.Battle.Formations
{
    public interface IFormationStrategy
    {
        Vector3 GetPosition(int index, int total, float spacing, Vector3 origin, Vector3 forward);
    }
}
