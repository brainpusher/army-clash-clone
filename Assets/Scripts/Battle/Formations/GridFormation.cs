using UnityEngine;

namespace ArmyClash.Battle.Formations
{
    public struct GridFormation : IFormationStrategy
    {
        private int _columns;

        public GridFormation(int columns) => _columns = Mathf.Max(1, columns);

        public Vector3 GetPosition(int index, int total, float spacing, Vector3 origin, Vector3 forward)
        {
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
            int col = index % _columns;
            int row = index / _columns;
            float totalWidth = (_columns - 1) * spacing;
            Vector3 startOffset = -right * (totalWidth * 0.5f);
            return origin + startOffset + right * (col * spacing) - forward * (row * spacing);
        }
    }
}
