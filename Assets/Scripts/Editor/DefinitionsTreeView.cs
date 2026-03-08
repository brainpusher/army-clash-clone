using System.Collections.Generic;
using ArmyClash.Editor.Sections;
using UnityEditor;
using UnityEngine;

namespace ArmyClash.Editor
{
    public sealed class DefinitionsTreeView
    {
        private static readonly Color SelectionColor = new(0.24f, 0.49f, 0.91f, 0.7f);
        private static readonly Color HeaderBgColor = new(0.5f, 0.5f, 0.5f, 0.12f);

        private readonly HashSet<int> _expandedSections = new();
        private Vector2 _scroll;

        public int SelectedSection { get; private set; }
        public int SelectedItem { get; set; } = -1;

        public void ExpandAll(int sectionCount)
        {
            _expandedSections.Clear();
            for (int i = 0; i < sectionCount; i++)
            {
                _expandedSections.Add(i);
            }
            SelectedItem = -1;
        }

        public void Draw(List<IDefinitionSection> sections, float width)
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll, GUILayout.Width(width));
            for (int s = 0; s < sections.Count; s++)
            {
                DrawSectionHeader(sections, s);
                if (!_expandedSections.Contains(s))
                {
                    continue;
                }
                for (int i = 0; i < sections[s].Count; i++)
                {
                    DrawItem(sections, s, i);
                }
            }
            EditorGUILayout.EndScrollView();
        }

        private void DrawSectionHeader(List<IDefinitionSection> sections, int sIdx)
        {
            var section = sections[sIdx];
            bool expanded = _expandedSections.Contains(sIdx);
            bool selected = SelectedSection == sIdx && SelectedItem < 0;

            float rowH = EditorGUIUtility.singleLineHeight + 4f;
            var rect = EditorGUILayout.GetControlRect(false, rowH);

            EditorGUI.DrawRect(rect, selected ? SelectionColor : HeaderBgColor);

            string countLabel = section.Count > 0 ? $"  ({section.Count})" : string.Empty;
            string arrow = expanded ? "\u25BC" : "\u25B6";
            string label = $"  {arrow}  {section.Name}{countLabel}";
            float addBtnWidth = section.CanAddItems ? 22f : 0f;
            var labelRect = new Rect(rect.x, rect.y + 1f, rect.width - addBtnWidth, rect.height);
            GUI.Label(labelRect, label, EditorStyles.boldLabel);

            if (section.CanAddItems)
            {
                var addRect = new Rect(rect.xMax - addBtnWidth, rect.y + 2f, addBtnWidth - 2f, rect.height - 4f);
                if (GUI.Button(addRect, "+", EditorStyles.miniButton))
                {
                    section.AddItem();
                    _expandedSections.Add(sIdx);
                    SelectedSection = sIdx;
                    SelectedItem = section.Count - 1;
                    return;
                }
            }

            if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
            {
                if (expanded)
                {
                    _expandedSections.Remove(sIdx);
                }
                else
                {
                    _expandedSections.Add(sIdx);
                }
                SelectedSection = sIdx;
                SelectedItem = -1;
                Event.current.Use();
            }
        }

        private void DrawItem(List<IDefinitionSection> sections, int sIdx, int itemIdx)
        {
            bool selected = SelectedSection == sIdx && SelectedItem == itemIdx;
            float rowH = EditorGUIUtility.singleLineHeight + 2f;
            var rect = EditorGUILayout.GetControlRect(false, rowH);

            if (selected)
            {
                EditorGUI.DrawRect(rect, SelectionColor);
            }

            var labelRect = new Rect(rect.x + 24f, rect.y + 1f, rect.width - 24f, rect.height);
            GUI.Label(labelRect, sections[sIdx].GetItemLabel(itemIdx));

            if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
            {
                SelectedSection = sIdx;
                SelectedItem = itemIdx;
                Event.current.Use();
            }
        }
    }
}
