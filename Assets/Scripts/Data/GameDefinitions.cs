using System.IO;
using UnityEngine;

namespace ArmyClash.Data
{
    public static class GameDefinitions
    {
        private const string ResourceKey = "GameDefinitions";

        public static BattleSettingsDef Battle { get; private set; } = LoadOrCreate();

        public static BattleSettingsDef CreateDefaults() => CreateBattleSettings();

        private static BattleSettingsDef LoadOrCreate()
        {
#if UNITY_EDITOR
            const string path = "Assets/Resources/GameDefinitions.json";
            if (File.Exists(path))
            {
                return JsonUtility.FromJson<BattleSettingsDef>(File.ReadAllText(path));
            }
#else
            var asset = Resources.Load<TextAsset>(ResourceKey);
            if (asset != null)
            {
                return JsonUtility.FromJson<BattleSettingsDef>(asset.text);
            }
#endif
            return null;
        }

        private static BattleSettingsDef CreateBattleSettings()
        {
            return new BattleSettingsDef
            {
                UnitsPerArmy = 20,
                ArmySpacing = 20f,
                UnitSpacing = 2f,
                ColumnsPerArmy = 5,
                TeamLeftColor = new Color(0f, 1f, 0.9f, 1f),
                TeamRightColor = new Color(1f, 0.2f, 1f, 1f),
                Shapes = new[]
                {
                    new ShapeDef ()
                },
                Sizes = new[]
                {
                    new SizeDef()
                },
                Colors = new[]
                {
                    new ColorDef ()
                }
            };
        }
    }
}
