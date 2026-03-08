using System;
using System.Collections.Generic;
using ArmyClash.Battle.Formations;
using ArmyClash.Battle.Targeting;
using ArmyClash.Data;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ArmyClash.Battle
{
    public sealed class ArmyManager
    {
        private readonly BattleSettingsDef _config;
        private readonly Transform _container1;
        private readonly Transform _container2;
        private List<Unit> _army1 = new();
        private List<Unit> _army2 = new();
        private Vector3 _origin1;
        private Vector3 _origin2;
        private Vector3 _forward1;
        private Vector3 _forward2;

        private ArmyStrategy _strategy1 = ArmyStrategy.Default;
        private ArmyStrategy _strategy2 = ArmyStrategy.Default;

        public List<Unit> Army1 => _army1;
        public List<Unit> Army2 => _army2;
        public ArmyStrategy Strategy1 => _strategy1;
        public ArmyStrategy Strategy2 => _strategy2;

        public event Action<Unit, Unit> UnitDied;

        public ArmyManager(
            BattleSettingsDef config,
            Transform armyLeftContainer,
            Transform armyRightContainer)
        {
            _config = config;
            _container1 = armyLeftContainer;
            _container2 = armyRightContainer;
        }

        public void SetFormation(int armyIndex, FormationType type)
        {
            if (armyIndex == 0)
            {
                _strategy1.SetFormation(type);
            }
            else
            {
                _strategy2.SetFormation(type);
            }
        }

        public void SetTargetPriority(int armyIndex, TargetPriority priority)
        {
            if (armyIndex == 0)
            {
                _strategy1.SetTargetPriority(priority);
            }
            else
            {
                _strategy2.SetTargetPriority(priority);
            }
        }

        public void Spawn()
        {
            Clear();

            var spawner = new ArmySpawner(_config);
            float halfSpacing = _config.ArmySpacing * 0.5f;
            _origin1 = new Vector3(-halfSpacing, 0f, 0f);
            _origin2 = new Vector3(halfSpacing, 0f, 0f);
            _forward1 = Vector3.right;
            _forward2 = Vector3.left;

            spawner.SetFormation(
                FormationFactory.Create(_strategy1.Formation, _config.ColumnsPerArmy)
            );
            _army1 = spawner.SpawnArmy(0, _origin1, _forward1, _container1);

            spawner.SetFormation(
                FormationFactory.Create(_strategy2.Formation, _config.ColumnsPerArmy)
            );
            _army2 = spawner.SpawnArmy(1, _origin2, _forward2, _container2);

            SubscribeDeathEvents(_army1);
            SubscribeDeathEvents(_army2);
        }

        public void Reform(int armyIndex)
        {
            List<Unit> army = armyIndex == 0 ? _army1 : _army2;
            ArmyStrategy strategy = armyIndex == 0 ? _strategy1 : _strategy2;
            Vector3 origin = armyIndex == 0 ? _origin1 : _origin2;
            Vector3 forward = armyIndex == 0 ? _forward1 : _forward2;

            IFormationStrategy formation = FormationFactory.Create(
                strategy.Formation, _config.ColumnsPerArmy
            );

            for (int i = 0; i < army.Count; i++)
            {
                Vector3 pos = formation.GetPosition(
                    i, army.Count, _config.UnitSpacing, origin, forward
                );
                army[i].WarpTo(pos);
                army[i].transform.rotation = Quaternion.LookRotation(forward);
            }
        }

        public void Clear()
        {
            UnsubscribeDeathEvents(_army1);
            UnsubscribeDeathEvents(_army2);
            _army1.Clear();
            _army2.Clear();
            DestroyChildren(_container1);
            DestroyChildren(_container2);
        }

        private static void DestroyChildren(Transform parent)
        {
            if (parent == null)
            {
                return;
            }
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Object.Destroy(parent.GetChild(i).gameObject);
            }
        }

        private void HandleUnitDied(Unit victim, Unit killer)
        {
            UnitDied?.Invoke(victim, killer);
        }

        private void SubscribeDeathEvents(List<Unit> army)
        {
            for (int i = 0; i < army.Count; i++)
            {
                army[i].Died += HandleUnitDied;
            }
        }

        private void UnsubscribeDeathEvents(List<Unit> army)
        {
            for (int i = 0; i < army.Count; i++)
            {
                if (army[i] != null)
                {
                    army[i].Died -= HandleUnitDied;
                }
            }
        }
    }
}
