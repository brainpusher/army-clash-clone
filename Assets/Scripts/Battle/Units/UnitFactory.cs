using ArmyClash.Data;
using UnityEngine;

namespace ArmyClash.Battle
{
    public sealed class UnitFactory
    {
        private readonly BattleSettingsDef _config;
        private readonly GameObject _cubePrefab;
        private readonly GameObject _spherePrefab;
        private readonly Material _teamLeftMaterial;
        private readonly Material _teamRightMaterial;

        public UnitFactory(BattleSettingsDef config)
        {
            _config = config;
            _cubePrefab = Resources.Load<GameObject>("Prefabs/Unit_Cube");
            _spherePrefab = Resources.Load<GameObject>("Prefabs/Unit_Sphere");
            _teamLeftMaterial = Resources.Load<Material>("Materials/TeamLeft_Mat");
            _teamRightMaterial = Resources.Load<Material>("Materials/TeamRight_Mat");
        }

        public Unit Create(UnitDefinition definition, int teamIndex, Vector3 position)
        {
            GameObject prefab = definition.Shape.Shape == UnitShape.Sphere
                ? _spherePrefab
                : _cubePrefab;

            var go = Object.Instantiate(prefab, position, Quaternion.identity);
            go.name = $"Unit_T{teamIndex}_{definition.Shape.Shape}" +
                      $"_{definition.Size.Size}_{definition.Color.UnitColor}";

            go.transform.localScale = Vector3.one * definition.Size.ScaleFactor;

            Material teamMat = teamIndex == 0 ? _teamLeftMaterial : _teamRightMaterial;
            var unit = go.GetComponent<Unit>();
            unit.Initialize(
                definition.CalculateStats(), teamIndex,
                definition.Color.DisplayColor, teamMat
            );
            return unit;
        }

        public UnitDefinition GenerateRandomDefinition()
        {
            return new UnitDefinition
            {
                Shape = _config.Shapes[Random.Range(0, _config.Shapes.Length)],
                Size = _config.Sizes[Random.Range(0, _config.Sizes.Length)],
                Color = _config.Colors[Random.Range(0, _config.Colors.Length)]
            };
        }
    }
}
