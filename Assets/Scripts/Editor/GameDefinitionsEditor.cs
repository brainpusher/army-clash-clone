using System.Collections.Generic;
using System.IO;
using ArmyClash.Data;
using ArmyClash.Editor.Sections;
using UnityEditor;
using UnityEngine;

namespace ArmyClash.Editor
{
    public sealed class GameDefinitionsEditor : EditorWindow
    {
        private const string JsonPath = "Assets/Resources/GameDefinitions.json";
        private const string PrefsTreeWidth = "ArmyClash_DefsTreeWidth";
        private const float DefaultTreeWidth = 200f;
        private const float MinTreeWidth = 130f;
        private const float MaxTreeWidth = 400f;
        private static readonly Color DividerColor = new(0.1f, 0.1f, 0.1f, 1f);

        private BattleSettingsDef _data;
        private List<IDefinitionSection> _sections;
        private DefinitionsTreeView _tree;
        private Vector2 _detailsScroll;
        private float _treeWidth;
        private bool _isResizing;

        [MenuItem("ArmyClash/Definitions Editor")]
        private static void Open() => GetWindow<GameDefinitionsEditor>("Definitions Editor");

        private void OnEnable()
        {
            _treeWidth = EditorPrefs.GetFloat(PrefsTreeWidth, DefaultTreeWidth);
            _tree = new DefinitionsTreeView();
            Load();
        }

        private void OnDisable() => EditorPrefs.SetFloat(PrefsTreeWidth, _treeWidth);

        private void OnGUI()
        {
            if (_data == null)
            {
                EditorGUILayout.HelpBox("No data loaded.", MessageType.Warning);
                return;
            }

            DrawToolbar();
            EditorGUILayout.BeginHorizontal();
            _tree.Draw(_sections, _treeWidth);
            DrawResizeHandle();
            DrawDetails();
            EditorGUILayout.EndHorizontal();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Button("Load", EditorStyles.toolbarButton, GUILayout.Width(60)))
            {
                Load();
            }
            if (GUILayout.Button("Save", EditorStyles.toolbarButton, GUILayout.Width(60)))
            {
                Save();
            }
            if (GUILayout.Button("Reset to Defaults", EditorStyles.toolbarButton, GUILayout.Width(130)))
            {
                if (EditorUtility.DisplayDialog("Reset", "Reset all definitions to code defaults?", "Reset", "Cancel"))
                {
                    _data = GameDefinitions.CreateDefaults();
                    RebuildSections();
                }
            }
            GUILayout.FlexibleSpace();
            GUILayout.Label(JsonPath, EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();
        }

        private void DrawDetails()
        {
            _detailsScroll = EditorGUILayout.BeginScrollView(_detailsScroll);
            EditorGUILayout.Space(4);

            int selSection = _tree.SelectedSection;
            int selItem = _tree.SelectedItem;

            if (selSection >= 0 && selSection < _sections.Count)
            {
                var section = _sections[selSection];
                using var _ = new EditorGUILayout.VerticalScope(EditorStyles.helpBox);
                section.DrawDetails(selItem);

                if (selItem >= 0 && section.CanAddItems)
                {
                    EditorGUILayout.Space(8);
                    GUI.backgroundColor = new Color(0.9f, 0.3f, 0.3f);
                    if (GUILayout.Button("Remove", GUILayout.Width(90)))
                    {
                        section.RemoveItem(selItem);
                        _tree.SelectedItem = Mathf.Min(selItem, section.Count - 1);
                    }
                    GUI.backgroundColor = Color.white;
                }
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawResizeHandle()
        {
            var rect = GUILayoutUtility.GetRect(4f, 0f, GUILayout.ExpandHeight(true));
            EditorGUI.DrawRect(rect, DividerColor);
            EditorGUIUtility.AddCursorRect(rect, MouseCursor.ResizeHorizontal);

            if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
            {
                _isResizing = true;
                Event.current.Use();
            }
            if (_isResizing && Event.current.type == EventType.MouseDrag)
            {
                _treeWidth = Mathf.Clamp(_treeWidth + Event.current.delta.x, MinTreeWidth, MaxTreeWidth);
                Event.current.Use();
                Repaint();
            }
            if (Event.current.type == EventType.MouseUp)
            {
                _isResizing = false;
            }
        }

        private void Load()
        {
            _data = File.Exists(JsonPath)
                ? JsonUtility.FromJson<BattleSettingsDef>(File.ReadAllText(JsonPath))
                : GameDefinitions.CreateDefaults();
            RebuildSections();
        }

        private void Save()
        {
            if (_data == null)
            {
                return;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(JsonPath)!);
            File.WriteAllText(JsonPath, JsonUtility.ToJson(_data, true));
            AssetDatabase.Refresh();
        }

        private void RebuildSections()
        {
            _sections = new List<IDefinitionSection>
            {
                new BattleSettingsSection(_data),
                new ShapesSection(_data),
                new SizesSection(_data),
                new ColorsSection(_data)
            };
            _tree.ExpandAll(_sections.Count);
        }
    }
}
