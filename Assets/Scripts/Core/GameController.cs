using ArmyClash.Battle;
using ArmyClash.Battle.Formations;
using ArmyClash.Battle.Targeting;
using ArmyClash.UI;
using UnityEngine;

namespace ArmyClash.Core
{
    public class GameController : MonoBehaviour
    {
        private BattleSimulator _simulator;
        private MainMenuUI _mainMenu;
        private BattleHUD _battleHUD;
        private ResultScreenUI _resultScreen;
        private KillFeedUI _killFeed;

        public void Initialize(
            BattleSimulator simulator, MainMenuUI mainMenu,
            BattleHUD battleHUD, ResultScreenUI resultScreen,
            KillFeedUI killFeed)
        {
            _simulator = simulator;
            _mainMenu = mainMenu;
            _battleHUD = battleHUD;
            _resultScreen = resultScreen;
            _killFeed = killFeed;

            SubscribeModel();
            SubscribeViews();
            ShowMainMenu();
        }

        private void OnDestroy()
        {
            UnsubscribeModel();
            UnsubscribeViews();
            _resultScreen?.Dispose();
            _battleHUD?.Dispose();
            _mainMenu?.Dispose();
            Time.timeScale = 1f;
        }

        private void SubscribeModel()
        {
            _simulator.BattleEnded += HandleBattleEnded;
            _simulator.UnitDied += HandleUnitDied;
        }

        private void UnsubscribeModel()
        {
            if (_simulator != null)
            {
                _simulator.BattleEnded -= HandleBattleEnded;
                _simulator.UnitDied -= HandleUnitDied;
            }
        }

        private void SubscribeViews()
        {
            _mainMenu.RandomizeRequested += HandleRandomize;
            _mainMenu.StartRequested += HandleStart;
            _mainMenu.FormationChanged += HandleFormationChanged;
            _mainMenu.TargetPriorityChanged += HandleTargetPriorityChanged;
            _resultScreen.MainMenuRequested += ShowMainMenu;
            _battleHUD.SpeedToggled += HandleSpeedToggled;
        }

        private void UnsubscribeViews()
        {
            if (_mainMenu != null)
            {
                _mainMenu.RandomizeRequested -= HandleRandomize;
                _mainMenu.StartRequested -= HandleStart;
                _mainMenu.FormationChanged -= HandleFormationChanged;
                _mainMenu.TargetPriorityChanged -= HandleTargetPriorityChanged;
            }
            if (_resultScreen != null)
            {
                _resultScreen.MainMenuRequested -= ShowMainMenu;
            }
            if (_battleHUD != null)
            {
                _battleHUD.SpeedToggled -= HandleSpeedToggled;
            }
        }

        private void ShowMainMenu()
        {
            _resultScreen.Hide();
            _battleHUD.Hide();
            _killFeed.Clear();
            _simulator.ClearArmies();
            _simulator.SpawnArmies();
            _mainMenu.Show(
                true,
                _simulator.Strategy1.Formation, _simulator.Strategy1.TargetPriority,
                _simulator.Strategy2.Formation, _simulator.Strategy2.TargetPriority
            );
        }

        private void HandleRandomize()
        {
            _simulator.SpawnArmies();
        }

        private void HandleStart()
        {
            _simulator.StartBattle();
            _mainMenu.Hide();
            _battleHUD.Show(
                _simulator.Army1Alive, _simulator.Army2Alive, _simulator.TotalPerArmy
            );
        }

        private void HandleFormationChanged(int armyIndex, FormationType type)
        {
            _simulator.SetFormation(armyIndex, type);
            _simulator.ReformArmy(armyIndex);
            _mainMenu.SyncFormationButtons(armyIndex, type);
        }

        private void HandleTargetPriorityChanged(int armyIndex, TargetPriority priority)
        {
            _simulator.SetTargetPriority(armyIndex, priority);
            _mainMenu.SyncTargetButtons(armyIndex, priority);
        }

        private void HandleBattleEnded(int winnerTeam)
        {
            Time.timeScale = 1f;
            _battleHUD.Hide();
            _resultScreen.Show(winnerTeam);
        }

        private void HandleUnitDied(Unit victim, Unit killer)
        {
            string killerName = killer != null ? ShortName(killer) : "Unknown";
            int killerTeam = killer != null ? killer.TeamIndex : victim.TeamIndex;
            _killFeed.AddEntry(killerName, killerTeam, ShortName(victim), victim.TeamIndex);
            _battleHUD.UpdateCounts(
                _simulator.Army1Alive, _simulator.Army2Alive, _simulator.TotalPerArmy
            );
        }

        private void HandleSpeedToggled(bool isFast)
        {
            Time.timeScale = isFast ? 3f : 1f;
        }

        private static string ShortName(Unit unit)
        {
            string name = unit.gameObject.name;
            int underscore = name.IndexOf('_', name.IndexOf('_') + 1);
            return underscore >= 0 ? name.Substring(underscore + 1) : name;
        }
    }
}
