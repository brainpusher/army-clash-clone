using System;
using ArmyClash.Data;
using UnityEngine.UIElements;

namespace ArmyClash.UI
{
    public sealed class ResultScreenUI
    {
        private readonly VisualElement _root;
        private readonly Label _resultLabel;
        private readonly Button _mainMenuButton;
        private readonly BattleSettingsDef _config;

        public event Action MainMenuRequested;

        public ResultScreenUI(VisualElement root, BattleSettingsDef config)
        {
            _root = root;
            _config = config;
            _resultLabel = root.Q<Label>("result-label");
            _mainMenuButton = root.Q<Button>("main-menu-button");
            _resultLabel.enableRichText = true;

            _mainMenuButton.clicked += HandleMainMenu;
        }

        public void Show(int winnerTeam)
        {
            _root.style.display = DisplayStyle.Flex;
            string teamName = winnerTeam == 0 ? "LEFT ARMY" : "RIGHT ARMY";
            string hex = _config.GetTeamHex(winnerTeam);
            _resultLabel.text = $"<color=#{hex}>{teamName}</color>\nWINS!";
        }

        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
        }

        public void Dispose()
        {
            _mainMenuButton.clicked -= HandleMainMenu;
        }

        private void HandleMainMenu()
        {
            Hide();
            MainMenuRequested?.Invoke();
        }
    }
}
