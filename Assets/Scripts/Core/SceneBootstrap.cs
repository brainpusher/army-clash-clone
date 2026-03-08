using ArmyClash.Battle;
using ArmyClash.Data;
using ArmyClash.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace ArmyClash.Core
{
    public sealed class SceneBootstrap : MonoBehaviour
    {
        [SerializeField] private UIDocument _uiDocument;
        [SerializeField] private BattleSimulator _simulator;
        [SerializeField] private GameController _controller;
        [SerializeField] private Transform _armyLeftContainer;
        [SerializeField] private Transform _armyRightContainer;

        private void Awake()
        {
            VisualElement root = _uiDocument.rootVisualElement;
            BattleSettingsDef settings = GameDefinitions.Battle;

            _simulator.Initialize(settings, _armyLeftContainer, _armyRightContainer);

            var mainMenu = new MainMenuUI(root.Q("main-menu"));
            var battleHUD = new BattleHUD(root.Q("battle-hud"));
            var resultScreen = new ResultScreenUI(root.Q("result-screen"), settings);
            var killFeed = new KillFeedUI(root.Q("kill-feed"), settings);

            _controller.Initialize(_simulator, mainMenu, battleHUD, resultScreen, killFeed);
        }
    }
}
