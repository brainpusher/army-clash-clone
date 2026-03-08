using System;
using System.Collections.Generic;
using ArmyClash.Battle.Formations;
using ArmyClash.Battle.Targeting;
using ArmyClash.Data;
using UnityEngine;

namespace ArmyClash.Battle
{
    public sealed class BattleSimulator : MonoBehaviour
    {
        private ArmyManager _armies;
        private TargetAssigner _targetAssigner;
        private int _army1Alive;
        private int _army2Alive;
        private bool _isRunning;

        public bool IsSpawned => _armies != null && _armies.Army1.Count > 0;
        public int Army1Alive => _army1Alive;
        public int Army2Alive => _army2Alive;
        public int TotalPerArmy { get; private set; }
        public ArmyStrategy Strategy1 => _armies.Strategy1;
        public ArmyStrategy Strategy2 => _armies.Strategy2;

        public event Action<int> BattleEnded;
        public event Action<Unit, Unit> UnitDied;

        public void Initialize(
            BattleSettingsDef config,
            Transform armyLeftContainer,
            Transform armyRightContainer)
        {
            TotalPerArmy = config.UnitsPerArmy;
            _armies = new ArmyManager(config, armyLeftContainer, armyRightContainer);
            _armies.UnitDied += HandleUnitDied;
        }

        public void SetFormation(int armyIndex, FormationType type) =>
            _armies.SetFormation(armyIndex, type);

        public void SetTargetPriority(int armyIndex, TargetPriority priority) =>
            _armies.SetTargetPriority(armyIndex, priority);

        public void SpawnArmies()
        {
            ClearArmies();
            _armies.Spawn();
            _army1Alive = _armies.Army1.Count;
            _army2Alive = _armies.Army2.Count;
        }

        public void ReformArmy(int armyIndex) => _armies.Reform(armyIndex);

        public void StartBattle()
        {
            if (!IsSpawned || _isRunning)
            {
                return;
            }

            _isRunning = true;
            _targetAssigner.AssignAll(
                _armies.Army1, _armies.Army2, _armies.Strategy1.TargetStrategy
            );
            _targetAssigner.AssignAll(
                _armies.Army2, _armies.Army1, _armies.Strategy2.TargetStrategy
            );
        }

        public void ClearArmies()
        {
            _armies?.Clear();
            _army1Alive = 0;
            _army2Alive = 0;
            _isRunning = false;
        }

        private void Update()
        {
            if (!_isRunning)
            {
                return;
            }

            float dt = Time.deltaTime;

            TickArmy(_armies.Army1, dt);
            TickArmy(_armies.Army2, dt);
            _targetAssigner.Reassign(
                _armies.Army1, _armies.Army2, _armies.Strategy1.TargetStrategy
            );
            _targetAssigner.Reassign(
                _armies.Army2, _armies.Army1, _armies.Strategy2.TargetStrategy
            );
        }

        private void TickArmy(List<Unit> army, float deltaTime)
        {
            for (int i = 0; i < army.Count; i++)
            {
                army[i].Tick(deltaTime);
            }
        }

        private void HandleUnitDied(Unit victim, Unit killer)
        {
            if (victim.TeamIndex == 0)
            {
                _army1Alive--;
            }
            else
            {
                _army2Alive--;
            }

            UnitDied?.Invoke(victim, killer);

            if (_army1Alive <= 0)
            {
                EndBattle(1);
            }
            else if (_army2Alive <= 0)
            {
                EndBattle(0);
            }
        }

        private void EndBattle(int winnerTeam)
        {
            _isRunning = false;
            BattleEnded?.Invoke(winnerTeam);
        }
    }
}
