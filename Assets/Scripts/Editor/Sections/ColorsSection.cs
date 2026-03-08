using ArmyClash.Data;
using UnityEditor;
using UnityEngine;

namespace ArmyClash.Editor.Sections
{
    public sealed class ColorsSection : ArrayDefinitionSection<ColorDef>
    {
        public ColorsSection(BattleSettingsDef data) : base(data) { }

        public override string Name => "Colors";

        protected override ColorDef[] GetItems() => Data.Colors;
        protected override void SetItems(ColorDef[] items) => Data.Colors = items;
        protected override string GetLabel(ColorDef item) => item.UnitColor.ToString();

        protected override void DrawFields(ref ColorDef item)
        {
            item.UnitColor = (UnitColor)EditorGUILayout.EnumPopup("Color Type", item.UnitColor);
            item.DisplayColor = EditorGUILayout.ColorField("Display Color", item.DisplayColor);
            item.StatModifier = DefinitionDrawerUtils.DrawStats(item.StatModifier);
        }
    }
}
