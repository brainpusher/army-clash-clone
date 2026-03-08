using System;
using UnityEngine;

namespace ArmyClash.Data
{
    [Serializable]
    public sealed class BattleSettingsDef
    {
        public int UnitsPerArmy;
        public float ArmySpacing;
        public float UnitSpacing;
        public int ColumnsPerArmy;
        public Color TeamLeftColor;
        public Color TeamRightColor;
        public ShapeDef[] Shapes;
        public SizeDef[] Sizes;
        public ColorDef[] Colors;

        public Color GetTeamColor(int teamIndex)
        {
            return teamIndex == 0 ? TeamLeftColor : TeamRightColor;
        }

        public string GetTeamHex(int teamIndex)
        {
            return ColorUtility.ToHtmlStringRGB(GetTeamColor(teamIndex));
        }
    }
}
