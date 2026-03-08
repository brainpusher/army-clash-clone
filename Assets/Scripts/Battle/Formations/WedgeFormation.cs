using UnityEngine;

namespace ArmyClash.Battle.Formations
{
    public struct WedgeFormation : IFormationStrategy
    {
        public Vector3 GetPosition(int index, int total, float spacing, Vector3 origin, Vector3 forward)
        {
            int row = 0;
            int consumed = 0;

            while (consumed + row + 1 <= index)
            {
                consumed += row + 1;
                row++;
            }

            int col = index - consumed;
            int unitsInRow = row + 1;

            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
            float rowOffset = -row * spacing;
            float colOffset = (col - (unitsInRow - 1) * 0.5f) * spacing * 0.6f;

            return origin + forward * rowOffset + right * colOffset;
        }
    }
}
