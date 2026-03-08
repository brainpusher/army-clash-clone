using System.Collections.Generic;
using ArmyClash.Battle.Formations;
using ArmyClash.Data;
using UnityEngine;

namespace ArmyClash.Battle
{
    public sealed class ArmySpawner
    {
        private readonly BattleSettingsDef _config;
        private readonly UnitFactory _factory;
        private IFormationStrategy _formation;

        public ArmySpawner(BattleSettingsDef config)
        {
            _config = config;
            _factory = new UnitFactory(config);
            _formation = new GridFormation(config.ColumnsPerArmy);
        }

        public void SetFormation(IFormationStrategy formation) => _formation = formation;

        public List<Unit> SpawnArmy(
            int teamIndex, Vector3 origin, Vector3 forward, Transform parent)
        {
            var units = new List<Unit>(_config.UnitsPerArmy);

            for (int i = 0; i < _config.UnitsPerArmy; i++)
            {
                Vector3 position = _formation.GetPosition(
                    i, _config.UnitsPerArmy, _config.UnitSpacing, origin, forward
                );

                UnitDefinition definition = _factory.GenerateRandomDefinition();
                Unit unit = _factory.Create(definition, teamIndex, position);
                unit.transform.rotation = Quaternion.LookRotation(forward);
                unit.transform.SetParent(parent, true);
                units.Add(unit);
            }

            return units;
        }
    }
}
