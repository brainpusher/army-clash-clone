using ArmyClash.Data;
using UnityEditor;

namespace ArmyClash.Editor.Sections
{
    public sealed class SizesSection : ArrayDefinitionSection<SizeDef>
    {
        public SizesSection(BattleSettingsDef data) : base(data) { }

        public override string Name => "Sizes";

        protected override SizeDef[] GetItems() => Data.Sizes;
        protected override void SetItems(SizeDef[] items) => Data.Sizes = items;
        protected override string GetLabel(SizeDef item) => item.Size.ToString();

        protected override void DrawFields(ref SizeDef item)
        {
            item.Size = (UnitSize)EditorGUILayout.EnumPopup("Size", item.Size);
            item.ScaleFactor = EditorGUILayout.FloatField("Scale Factor", item.ScaleFactor);
            item.StatModifier = DefinitionDrawerUtils.DrawStats(item.StatModifier);
        }
    }
}
