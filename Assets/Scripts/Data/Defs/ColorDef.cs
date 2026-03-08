using System;
using UnityEngine;

namespace ArmyClash.Data
{
    [Serializable]
    public struct ColorDef
    {
        public UnitColor UnitColor;
        public UnitStats StatModifier;
        public Color DisplayColor;
    }
}
