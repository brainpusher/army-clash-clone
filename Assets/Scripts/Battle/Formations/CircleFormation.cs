using UnityEngine;

namespace ArmyClash.Battle.Formations
{
    public struct CircleFormation : IFormationStrategy
    {
        public Vector3 GetPosition(int index, int total, float spacing, Vector3 origin, Vector3 forward)
        {
            if (total <= 1)
            {
                return origin;
            }

            float radius = total * spacing / (2f * Mathf.PI);
            float angle = (2f * Mathf.PI / total) * index;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            return origin + new Vector3(x, 0f, z);
        }
    }
}
