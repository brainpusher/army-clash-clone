namespace ArmyClash.Battle.Formations
{
    public static class FormationFactory
    {
        public static IFormationStrategy Create(FormationType type, int columns)
        {
            return type switch
            {
                FormationType.Wedge => new WedgeFormation(),
                FormationType.Circle => new CircleFormation(),
                _ => new GridFormation(columns)
            };
        }
    }
}
