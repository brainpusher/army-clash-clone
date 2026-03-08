using System;
using ArmyClash.Data;
using UnityEditor;

namespace ArmyClash.Editor.Sections
{
    public interface IDefinitionSection
    {
        string Name { get; }
        int Count { get; }
        bool CanAddItems { get; }
        string GetItemLabel(int index);
        void DrawDetails(int selectedIndex);
        void AddItem();
        void RemoveItem(int index);
    }

    public abstract class ArrayDefinitionSection<T> : IDefinitionSection where T : struct
    {
        protected readonly BattleSettingsDef Data;

        protected ArrayDefinitionSection(BattleSettingsDef data) => Data = data;

        public abstract string Name { get; }
        public bool CanAddItems => true;
        public int Count => GetItems()?.Length ?? 0;

        protected abstract T[] GetItems();
        protected abstract void SetItems(T[] items);
        protected abstract string GetLabel(T item);
        protected abstract void DrawFields(ref T item);

        public string GetItemLabel(int index)
        {
            var items = GetItems();
            bool valid = items != null && index >= 0 && index < items.Length;
            return valid ? GetLabel(items[index]) : string.Empty;
        }

        public void DrawDetails(int index)
        {
            var items = GetItems();
            if (items == null || index < 0 || index >= items.Length)
            {
                EditorGUILayout.HelpBox($"Select an item or press + to add a new {Name} entry.", MessageType.None);
                return;
            }
            var item = items[index];
            DrawFields(ref item);
            items[index] = item;
        }

        public void AddItem()
        {
            var items = GetItems() ?? Array.Empty<T>();
            ArrayUtility.Add(ref items, new T());
            SetItems(items);
        }

        public void RemoveItem(int index)
        {
            var items = GetItems();
            if (items == null || index < 0 || index >= items.Length)
            {
                return;
            }
            ArrayUtility.RemoveAt(ref items, index);
            SetItems(items);
        }
    }
}
