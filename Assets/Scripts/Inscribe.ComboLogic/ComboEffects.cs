using UnityEngine;
using Inscribe.Core;

namespace Inscribe.ComboLogic
{
    /// <summary>Behaviour of an equipped combo. Stat modifiers live in ComboRecipe; gameplay effects live here.</summary>
    public interface IComboEffect
    {
        void OnEquip();
        void OnUnequip();
    }

    public sealed class IncomingDamage
    {
        public float RawDamage;
        public float FinalDamage;
        public float DamageReduction;
        public float Heal;
        public bool Cancelled;
        public bool UseShield;
    }

    /// <summary>Hooks into PlayerScript.TakeDamage. Lower Priority runs first.</summary>
    public interface IDamageTakenEffect : IComboEffect
    {
        int Priority { get; }
        void OnIncomingDamage(IncomingDamage damage);
    }

    public sealed class BulletHitInfo
    {
        public bool IsCrit;
        public float BaseDamage;
        public float FinalDamage;
        public float ExplosionDamage;
        public bool Explode;
        public bool Pierce;
        public Vector2 Position;
    }

    public interface IBulletHitEffect : IComboEffect
    {
        void OnBulletHit(BulletHitInfo hit);
    }

    public interface IGunFireEffect : IComboEffect
    {
        bool BlocksDefaultFire { get; }
        int ModifyBulletCount(int count);
        float ModifyDamageMultiplier(int bulletIndex, float currentMultiplier);
    }

    public sealed class DashContext
    {
        public Rigidbody2D Rigidbody;
        public Vector2 Direction;
        public float Distance;
    }

    public interface IDashEffect : IComboEffect
    {
        bool ReplacesDash { get; }
        void PerformDash(DashContext context);
        void OnDashContact(IDamageable target);
    }
}
