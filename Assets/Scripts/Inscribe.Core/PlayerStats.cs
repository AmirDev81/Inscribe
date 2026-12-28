using System.Collections.Generic;
using UnityEngine;
using System;
namespace Inscribe.Core
{
    public class PlayerStats : Singleton<PlayerStats>
    {
        public const int StartingShards = 20;

        public Stat AttackDamage { get; private set; }
        public Stat Firerate { get; private set; }//-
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
        public Stat DashCooldown { get; private set; }//-
        public Stat DashDistance { get; private set; }
        public Stat DashCharge { get; private set; }
        public Stat DashInvincibility { get; private set; }

        public int ActivationRunes { get; private set; }

        public event Action<int> ActivationRunesChanged;
        public event Action<int> ShardsChanged;
        public void AddActivationRunes(int amount)
        {
            if (amount <= 0)
                return;

            ActivationRunes += amount;
            ActivationRunesChanged?.Invoke(ActivationRunes);
        }

        public bool TrySpendActivationRune()
        {
            if (ActivationRunes <= 0)
                return false;

            ActivationRunes--;
            ActivationRunesChanged?.Invoke(ActivationRunes);
            return true;
        }

        /// <summary>Damage multiplier for each extra projectile fired by a single shot (index 0 = first bullet).</summary>
        public List<Stat> ProjectileDamagePercent { get; private set; } = new List<Stat>();

        public int RoomCleared { get; private set; }

        public int Shards { get; private set; } = StartingShards;

        public const int StartingRingReplacementCost = 3;
        public const int RingReplacementCostIncrement = 2;

        public int RingReplacementsThisRun { get; private set; }

        public int NextRingReplacementCost =>
            StartingRingReplacementCost +
            RingReplacementsThisRun * RingReplacementCostIncrement;


        private readonly Dictionary<AllStats, Stat> statLookup = new();
        private readonly List<Stat> allStats = new();
        private FlatModifier roomHpRegenModifier;

        public void ModifyRoomCleared(int value)
        {
            RoomCleared += value;
            UpdateHpRegen();
        }

        public void AddProjectile(float p)
        {
            ProjectileDamagePercent.Add(new Stat(p, AllStats.ProjectileDamagePercent));
        }

        /// <summary>Safe lookup of a bullet's damage multiplier; never throws on out-of-range indices.</summary>
        public float GetProjectileDamageMultiplier(int index)
        {
            if (ProjectileDamagePercent.Count == 0) return 1f;
            int clamped = Mathf.Clamp(index, 0, ProjectileDamagePercent.Count - 1);
            return ProjectileDamagePercent[clamped].Value;
        }

        public void ModifyShards(int value)
        {
            Shards += value;
            Shards = Mathf.Max(0, Shards);
            ShardsChanged?.Invoke(Shards);
        }

        public bool TrySpendShards(int amount)
        {
            if (Shards < amount) return false;
            Shards -= amount;
            ShardsChanged?.Invoke(Shards);
            return true;
        }
        public bool TryPurchaseRingReplacement()
        {
            if (!TrySpendShards(NextRingReplacementCost))
                return false;

            RingReplacementsThisRun++;
            return true;
        }

        /// <summary>Resets everything that belongs to a single run. Meta progress lives elsewhere.</summary>
        public void ResetRun()
        {
            RoomCleared = 0;
            Shards = StartingShards;
            ShardsChanged?.Invoke(Shards);
            RingReplacementsThisRun = 0;
            if (allStats.Count == 0) return;

            foreach (var stat in allStats)
                stat.ResetModifiers();
            foreach (var stat in ProjectileDamagePercent)
                stat.ResetModifiers();
            ActivationRunes = 0;
            ActivationRunesChanged?.Invoke(ActivationRunes);
            UpdateHpRegen();
        }

        private void Awake()
        {
            AttackDamage = new Stat(7, AllStats.AttackDamage);
            Firerate = new Stat(0.4f, AllStats.Firerate);
            MaxHealth = new MaxHpStat(100, AllStats.MaxHealth);
            MoveSpeed = new Stat(3, AllStats.MoveSpeed);
            CritChance = new Stat(0.05f, AllStats.CritChance);
            CritDamage = new Stat(1.5f, AllStats.CritDamage);
            ProjectileSpeed = new Stat(45f, AllStats.ProjectileSpeed);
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

            allStats.AddRange(new[]
            {
                AttackDamage, Firerate, MaxHealth, MoveSpeed, CritChance, CritDamage,
                ProjectileSpeed, Range, ProjectileCount, Armor, HPRegen, HPRegenPerRoom,
                DamageReduction, DashCooldown, DashDistance, DashCharge, DashInvincibility,
                ProjectileDamagePercent[0]
            });

            foreach (var stat in allStats)
                statLookup[stat.statType] = stat;
        }

        /// <summary>Returns the stat for a type, or null if the type has no single backing stat.</summary>
        public Stat TargetStat(AllStats statType)
        {
            if (statLookup.TryGetValue(statType, out var stat))
                return stat;

            if (statType == AllStats.ProjectileDamagePercent && ProjectileDamagePercent.Count > 0)
                return ProjectileDamagePercent[0];

            return null;
        }

        public void UpdateHpRegen()
        {
            roomHpRegenModifier?.Remove();
            roomHpRegenModifier = new FlatModifier(HPRegen, RoomCleared * HPRegenPerRoom.Value);
            roomHpRegenModifier.Apply();
        }
    }
}
