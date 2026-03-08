using System;
using UnityEngine.UIElements;

namespace ArmyClash.UI
{
    public class BattleHUD
    {
        private readonly VisualElement _root;
        private readonly Label _army1CountLabel;
        private readonly Label _army2CountLabel;
        private readonly VisualElement _army1BarFill;
        private readonly VisualElement _army2BarFill;
        private readonly Button _speedButton;
        private bool _isFastMode;

        public event Action<bool> SpeedToggled;

        public BattleHUD(VisualElement root)
        {
            _root = root;
            _army1CountLabel = root.Q<Label>("army1-count");
            _army2CountLabel = root.Q<Label>("army2-count");
            _army1BarFill = root.Q("army1-bar-fill");
            _army2BarFill = root.Q("army2-bar-fill");
            _speedButton = root.Q<Button>("speed-button");

            _speedButton.clicked += HandleSpeedToggle;
        }

        public void Show(int army1Alive, int army2Alive, int totalPerArmy)
        {
            _root.style.display = DisplayStyle.Flex;
            _isFastMode = false;
            _speedButton.text = "x1";
            UpdateCounts(army1Alive, army2Alive, totalPerArmy);
        }

        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
        }

        public void UpdateCounts(int army1Alive, int army2Alive, int totalPerArmy)
        {
            _army1CountLabel.text = $"{army1Alive}/{totalPerArmy}";
            _army2CountLabel.text = $"{army2Alive}/{totalPerArmy}";
            float ratio1 = (float)army1Alive / totalPerArmy;
            float ratio2 = (float)army2Alive / totalPerArmy;
            _army1BarFill.style.width = Length.Percent(ratio1 * 100f);
            _army2BarFill.style.width = Length.Percent(ratio2 * 100f);
        }

        public void Dispose()
        {
            _speedButton.clicked -= HandleSpeedToggle;
        }

        private void HandleSpeedToggle()
        {
            _isFastMode = !_isFastMode;
            _speedButton.text = _isFastMode ? "x3" : "x1";
            SpeedToggled?.Invoke(_isFastMode);
        }
    }
}
