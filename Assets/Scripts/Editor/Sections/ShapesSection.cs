using ArmyClash.Data;
using UnityEditor;

namespace ArmyClash.Editor.Sections
{
    public sealed class ShapesSection : ArrayDefinitionSection<ShapeDef>
    {
        public ShapesSection(BattleSettingsDef data) : base(data) { }

        public override string Name => "Shapes";

        protected override ShapeDef[] GetItems() => Data.Shapes;
        protected override void SetItems(ShapeDef[] items) => Data.Shapes = items;
        protected override string GetLabel(ShapeDef item) => item.Shape.ToString();

        protected override void DrawFields(ref ShapeDef item)
        {
            item.Shape = (UnitShape)EditorGUILayout.EnumPopup("Shape", item.Shape);
            item.StatModifier = DefinitionDrawerUtils.DrawStats(item.StatModifier);
        }
    }
}
