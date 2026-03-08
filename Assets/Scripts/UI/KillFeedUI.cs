using System.Collections.Generic;
using ArmyClash.Data;
using UnityEngine.UIElements;

namespace ArmyClash.UI
{
    public sealed class KillFeedUI
    {
        private readonly VisualElement _container;
        private readonly BattleSettingsDef _config;
        private readonly List<Label> _entries = new();
        private const int MaxEntries = 5;
        private const long EntryLifetimeMs = 3000L;

        public KillFeedUI(VisualElement container, BattleSettingsDef config)
        {
            _container = container;
            _config = config;
        }

        public void AddEntry(
            string killerName, int killerTeam,
            string victimName, int victimTeam)
        {
            if (_entries.Count >= MaxEntries)
            {
                RemoveEntry(_entries[0]);
            }

            string coloredKiller = WrapInColor(killerName, killerTeam);
            string coloredVictim = WrapInColor(victimName, victimTeam);


            var label = new Label($"{coloredKiller} killed {coloredVictim}");
            label.enableRichText = true;
            label.AddToClassList("kill-entry");
            _container.Add(label);
            _entries.Add(label);

            label.schedule.Execute(() => RemoveEntry(label)).ExecuteLater(EntryLifetimeMs);
        }

        public void Clear()
        {
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                RemoveEntry(_entries[i]);
            }
        }

        private void RemoveEntry(Label label)
        {
            if (!_entries.Contains(label))
            {
                return;
            }
            label.RemoveFromHierarchy();
            _entries.Remove(label);
        }

        private string WrapInColor(string text, int teamIndex)
        {
            string hex = _config.GetTeamHex(teamIndex);
            return $"<color=#{hex}>{text}</color>";
        }
    }
}
