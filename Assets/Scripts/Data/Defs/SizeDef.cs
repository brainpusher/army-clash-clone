using System;

namespace ArmyClash.Data
{
    [Serializable]
    public struct SizeDef
    {
        public UnitSize Size;
        public UnitStats StatModifier;
        public float ScaleFactor;
    }
}
