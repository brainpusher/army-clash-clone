using ArmyClash.Data;
using UnityEditor;

namespace ArmyClash.Editor.Sections
{
    internal static class DefinitionDrawerUtils
    {
        public static UnitStats DrawStats(UnitStats stats)
        {
            EditorGUILayout.LabelField("Stat Modifier", EditorStyles.miniLabel);
            EditorGUI.indentLevel++;
            stats.Hp = EditorGUILayout.FloatField("HP", stats.Hp);
            stats.Atk = EditorGUILayout.FloatField("ATK", stats.Atk);
            stats.Speed = EditorGUILayout.FloatField("Speed", stats.Speed);
            stats.AtkSpd = EditorGUILayout.FloatField("AtkSpd", stats.AtkSpd);
            EditorGUI.indentLevel--;
            return stats;
        }
    }
}
