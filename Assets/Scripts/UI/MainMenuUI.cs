using System;
using ArmyClash.Battle.Formations;
using ArmyClash.Battle.Targeting;
using UnityEngine.UIElements;

namespace ArmyClash.UI
{
    public sealed class MainMenuUI
    {
        private readonly VisualElement _root;
        private readonly Button _randomizeButton;
        private readonly Button _startButton;
        private readonly ArmyPanel _left;
        private readonly ArmyPanel _right;

        public event Action RandomizeRequested;
        public event Action StartRequested;
        public event Action<int, FormationType> FormationChanged;
        public event Action<int, TargetPriority> TargetPriorityChanged;

        public MainMenuUI(VisualElement root)
        {
            _root = root;
            _randomizeButton = root.Q<Button>("randomize-button");
            _startButton = root.Q<Button>("start-button");

            _left = new ArmyPanel(root, "left");
            _right = new ArmyPanel(root, "right");

            _randomizeButton.clicked += () => RandomizeRequested?.Invoke();
            _startButton.clicked += () => StartRequested?.Invoke();
            _startButton.SetEnabled(false);

            BindPanel(_left, 0);
            BindPanel(_right, 1);
        }

        public void Show(
            bool canStart,
            FormationType formationLeft, TargetPriority targetLeft,
            FormationType formationRight, TargetPriority targetRight)
        {
            _root.style.display = DisplayStyle.Flex;
            _startButton.SetEnabled(canStart);
            SyncFormationButtons(0, formationLeft);
            SyncFormationButtons(1, formationRight);
            SyncTargetButtons(0, targetLeft);
            SyncTargetButtons(1, targetRight);
        }

        public void SetStartEnabled(bool enabled) => _startButton.SetEnabled(enabled);

        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
        }

        public void Dispose()
        {
        }

        public void SyncFormationButtons(int armyIndex, FormationType active)
        {
            ArmyPanel panel = armyIndex == 0 ? _left : _right;
            SetSelected(panel.FormationGrid, active == FormationType.Grid);
            SetSelected(panel.FormationWedge, active == FormationType.Wedge);
            SetSelected(panel.FormationCircle, active == FormationType.Circle);
        }

        public void SyncTargetButtons(int armyIndex, TargetPriority active)
        {
            ArmyPanel panel = armyIndex == 0 ? _left : _right;
            SetSelected(panel.TargetNearest, active == TargetPriority.Nearest);
            SetSelected(panel.TargetWeakest, active == TargetPriority.Weakest);
            SetSelected(panel.TargetStrongest, active == TargetPriority.Strongest);
        }

        private void BindPanel(ArmyPanel panel, int armyIndex)
        {
            panel.FormationGrid.clicked += () => FormationChanged?.Invoke(armyIndex, FormationType.Grid);
            panel.FormationWedge.clicked += () => FormationChanged?.Invoke(armyIndex, FormationType.Wedge);
            panel.FormationCircle.clicked += () => FormationChanged?.Invoke(armyIndex, FormationType.Circle);
            panel.TargetNearest.clicked += () => TargetPriorityChanged?.Invoke(armyIndex, TargetPriority.Nearest);
            panel.TargetWeakest.clicked += () => TargetPriorityChanged?.Invoke(armyIndex, TargetPriority.Weakest);
            panel.TargetStrongest.clicked += () => TargetPriorityChanged?.Invoke(armyIndex, TargetPriority.Strongest);
        }

        private static void SetSelected(Button button, bool selected)
        {
            if (selected)
            {
                button.AddToClassList("selected");
            }
            else
            {
                button.RemoveFromClassList("selected");
            }
        }

        private struct ArmyPanel
        {
            public readonly Button FormationGrid;
            public readonly Button FormationWedge;
            public readonly Button FormationCircle;
            public readonly Button TargetNearest;
            public readonly Button TargetWeakest;
            public readonly Button TargetStrongest;

            public ArmyPanel(VisualElement root, string prefix)
            {
                FormationGrid = root.Q<Button>($"{prefix}-formation-grid");
                FormationWedge = root.Q<Button>($"{prefix}-formation-wedge");
                FormationCircle = root.Q<Button>($"{prefix}-formation-circle");
                TargetNearest = root.Q<Button>($"{prefix}-target-nearest");
                TargetWeakest = root.Q<Button>($"{prefix}-target-weakest");
                TargetStrongest = root.Q<Button>($"{prefix}-target-strongest");
            }
        }
    }
}
