using Inscribe.ComboLogic;
using Inscribe.Core;

namespace Inscribe.Player
{
    // Gameplay behaviour for each combo. Stat modifiers come from ComboRecipe;
    // these handlers only contain the rules that cannot be expressed as stats.

    public sealed class NovaEffect : IBulletHitEffect
    {
        public void OnEquip() { }
        public void OnUnequip() { }

        public void OnBulletHit(BulletHitInfo hit)
        {
            if (!hit.IsCrit) return;
            hit.Explode = true;
            hit.ExplosionDamage = hit.BaseDamage;
        }
    }

    public sealed class RazorEffect : IBulletHitEffect
    {
        private const float CritDamageMultiplier = 1.12f;

        public void OnEquip() { }
        public void OnUnequip() { }

        public void OnBulletHit(BulletHitInfo hit)
        {
            if (!hit.IsCrit) return;
            hit.FinalDamage *= CritDamageMultiplier;
            hit.Pierce = true;
        }
    }

    public sealed class BarrageEffect : IGunFireEffect
    {
        private const int BulletsPerShot = 5;
        private const float DamageMultiplier = 0.7f;

        public bool BlocksDefaultFire => false;

        public void OnEquip() { }
        public void OnUnequip() { }

        public int ModifyBulletCount(int count) => BulletsPerShot;
        public float ModifyDamageMultiplier(int bulletIndex, float currentMultiplier) => DamageMultiplier;
    }

    public sealed class FortressEffect : IDamageTakenEffect
    {
        private readonly PlayerScript player;

        public int Priority => 20;

        public FortressEffect(PlayerScript player)
        {
            this.player = player;
        }

        public void OnEquip() => player.SetFortress(true);
        public void OnUnequip() => player.SetFortress(false);

        public void OnIncomingDamage(IncomingDamage damage)
        {
            if (damage.Cancelled) return;
            damage.UseShield = true;
        }
    }

    public sealed class BastionEffect : IDamageTakenEffect
    {
        private bool charge;

        public int Priority => 0;

        public void OnEquip() => charge = true;
        public void OnUnequip() => charge = false;

        public void OnIncomingDamage(IncomingDamage damage)
        {
            if (damage.Cancelled || !charge) return;
            charge = false;
            damage.Cancelled = true;
        }
    }

    public sealed class RegrowthEffect : IDamageTakenEffect
    {
        private const float Threshold = 7f;
        private const float HealAmount = 2f;

        public int Priority => 10;

        public void OnEquip() { }
        public void OnUnequip() { }

        public void OnIncomingDamage(IncomingDamage damage)
        {
            if (damage.Cancelled) return;

            float afterPercentOnly = damage.RawDamage * (1f - damage.DamageReduction);
            if (afterPercentOnly < Threshold)
            {
                damage.Heal += HealAmount;
                damage.Cancelled = true;
            }
        }
    }

    public sealed class BlinkEffect : IDashEffect
    {
        public bool ReplacesDash => true;

        public void OnEquip() { }
        public void OnUnequip() { }

        public void PerformDash(DashContext context)
        {
            context.Rigidbody.MovePosition(context.Rigidbody.position + context.Direction * context.Distance);
        }

        public void OnDashContact(IDamageable target) { }
    }

    public sealed class PhaseEffect : IDashEffect
    {
        private const float DamageMultiplier = 0.5f;

        public bool ReplacesDash => false;

        public void OnEquip() { }
        public void OnUnequip() { }

        public void PerformDash(DashContext context) { }

        public void OnDashContact(IDamageable target)
        {
            var stats = PlayerStats.Instance;
            if (stats == null) return;
            target.TakeDamage(stats.AttackDamage.Value * DamageMultiplier);
        }
    }
}
