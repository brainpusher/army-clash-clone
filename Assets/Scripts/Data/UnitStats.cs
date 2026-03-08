using System;

namespace ArmyClash.Data
{
    [Serializable]
    public struct UnitStats
    {
        public float Hp;
        public float Atk;
        public float Speed;
        public float AtkSpd;

        public static UnitStats Base => new()
        {
            Hp = 100f,
            Atk = 10f,
            Speed = 10f,
            AtkSpd = 1f
        };

        public static UnitStats operator +(UnitStats a, UnitStats b)
        {
            return new UnitStats
            {
                Hp = a.Hp + b.Hp,
                Atk = a.Atk + b.Atk,
                Speed = a.Speed + b.Speed,
                AtkSpd = a.AtkSpd + b.AtkSpd
            };
        }
    }
}
