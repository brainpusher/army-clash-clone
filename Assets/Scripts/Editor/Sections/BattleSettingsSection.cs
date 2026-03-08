using ArmyClash.Data;
using UnityEditor;

namespace ArmyClash.Editor.Sections
{
    public sealed class BattleSettingsSection : IDefinitionSection
    {
        private readonly BattleSettingsDef _data;

        public BattleSettingsSection(BattleSettingsDef data) => _data = data;

        public string Name => "Battle Settings";
        public int Count => 0;
        public bool CanAddItems => false;

        public string GetItemLabel(int index) => string.Empty;

        public void DrawDetails(int _)
        {
            EditorGUILayout.LabelField("Battle Settings", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);
            _data.UnitsPerArmy = EditorGUILayout.IntField("Units Per Army", _data.UnitsPerArmy);
            _data.ArmySpacing = EditorGUILayout.FloatField("Army Spacing", _data.ArmySpacing);
            _data.UnitSpacing = EditorGUILayout.FloatField("Unit Spacing", _data.UnitSpacing);
            _data.ColumnsPerArmy = EditorGUILayout.IntField("Columns Per Army", _data.ColumnsPerArmy);
            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Team Colors", EditorStyles.boldLabel);
            _data.TeamLeftColor = EditorGUILayout.ColorField("Left Army", _data.TeamLeftColor);
            _data.TeamRightColor = EditorGUILayout.ColorField("Right Army", _data.TeamRightColor);
        }

        public void AddItem() { }
        public void RemoveItem(int index) { }
    }
}
