using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Inscribe.Core
{
    public class PlayerStats : Singleton<PlayerStats>
    {
        public Stat AttackDamage { get; private set; }
        public Stat Firerate { get; private set; }
        public Stat MaxHealth { get; private set; }
        public Stat MoveSpeed { get; private set; }
        public Stat CritChance { get; private set; }
        public Stat CritDamage { get; private set; }
        public Stat ProjectileSpeed { get; private set; }
        public Stat Range { get; private set; }
        public Stat ProjectileCount { get; private set; }
        public Stat Armor { get; private set; }
        public Stat HPRegen { get; private set; }
        public Stat HPRegenPerRoom { get; private set; }
        public Stat DamageReduction { get; private set; }
        public Stat DashCooldown { get; private set; }
        public Stat DashDistance { get; private set; }
        public Stat DashCharge { get; private set; }
        public Stat DashInvincibility { get; private set; }
        public List<Stat> ProjectileDamagePercent { get; private set; } = new List<Stat>();

        public int RoomCleared;

        public int Shards { get; private set; } = 20;

        List<Stat> AllStatsList;

        public void ModifyRoomCleared(int value)
        {
            RoomCleared += value;
            UpdateHpRegen();
        }

        public void AddProjectile(float p)
        {
            ProjectileDamagePercent.Add(new Stat(p, AllStats.ProjectileDamagePercent));
        }

        public void ModifyShards(int value)
        {
            Shards += value;
            Shards = Mathf.Max(0, Shards);
        }

        public bool TrySpendShards(int amount)
        {
            if (Shards < amount) return false;
            Shards -= amount;
            return true;
        }


        private void Awake()
        {
            AttackDamage = new Stat(7, AllStats.AttackDamage);
            Firerate = new Stat(0.4f, AllStats.Firerate);
            MaxHealth = new MaxHpStat(100, AllStats.MaxHealth);
            MoveSpeed = new Stat(3, AllStats.MoveSpeed);
            CritChance = new Stat(0.05f, AllStats.CritChance);
            CritDamage = new Stat(1.5f, AllStats.CritDamage);
            ProjectileSpeed = new Stat(30f, AllStats.ProjectileSpeed);
            Range = new Stat(5, AllStats.Range);
            ProjectileCount = new Stat(1, AllStats.ProjectileCount);
            Armor = new Stat(1, AllStats.Armor);
            HPRegen = new Stat(0.3f, AllStats.HPRegen);
            HPRegenPerRoom = new Stat(0, AllStats.HPRegenPerRoom);
            DamageReduction = new Stat(0, AllStats.DamageReduction);
            DashCooldown = new Stat(2.5f, AllStats.DashCooldown);
            DashDistance = new Stat(0.1f, AllStats.DashDistance);
            DashCharge = new Stat(1, AllStats.DashCharge);
            DashInvincibility = new Stat(0.25f, AllStats.DashInvincibility);
            ProjectileDamagePercent.Add(new Stat(1f, AllStats.ProjectileDamagePercent));

            AllStatsList = new List<Stat> { AttackDamage, Firerate, MaxHealth, MoveSpeed, CritChance, CritDamage, ProjectileSpeed, Range, ProjectileCount, Armor,
            HPRegen, HPRegenPerRoom, DamageReduction, DashCooldown, DashDistance, DashCharge, DashInvincibility,ProjectileDamage()};

        }

        public Stat TargetStat(AllStats statType)
        {
            return AllStatsList.Where(t => t.statType == statType).FirstOrDefault();

        }

        public Stat ProjectileDamage()
        {
            return ProjectileDamagePercent[(int)ProjectileCount.Value - 1];
        }


        public void UpdateHpRegen()
        {
            HPRegen.ResetModifiers();
            new FlatModifier(HPRegen, RoomCleared * HPRegenPerRoom.Value).Apply();
        }
    }
}