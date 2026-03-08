namespace ArmyClash.Data
{
    public struct UnitDefinition
    {
        public ShapeDef Shape;
        public SizeDef Size;
        public ColorDef Color;

        public UnitStats CalculateStats()
        {
            return UnitStats.Base + Shape.StatModifier + Size.StatModifier + Color.StatModifier;
        }
    }
}
