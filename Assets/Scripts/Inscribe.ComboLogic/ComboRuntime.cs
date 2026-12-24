using Inscribe.Core;
using System;
using System.Collections.Generic;

namespace Inscribe.ComboLogic
{
    /// <summary>
    /// Owns the player's combo effect handlers, tracks which ones are active and exposes
    /// the hook points gameplay systems call instead of checking ComboType by hand.
    /// </summary>
    public sealed class ComboRuntime : IDisposable
    {
        private readonly Dictionary<ComboType, IComboEffect> registered = new();
        private readonly HashSet<ComboType> active = new();
        private readonly List<IDamageTakenEffect> damageEffects = new();
        private bool disposed;

        public ComboRuntime()
        {
            CombosActive.OnComboToggled += HandleComboToggled;
        }

        public void Register(ComboType type, IComboEffect effect)
        {
            if (effect == null) return;

            registered[type] = effect;

            if (effect is IDamageTakenEffect damageEffect)
            {
                damageEffects.Add(damageEffect);
                damageEffects.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            }

            // The combo may already have been equipped before this handler was registered
            // (e.g. Inventory.Start ran before PlayerScript.Start).
            if (CombosActive.IsActive(type) && active.Add(type))
                effect.OnEquip();
        }

        private void HandleComboToggled(ComboType type, bool toggledOn)
        {
            if (disposed || !registered.TryGetValue(type, out var effect)) return;

            if (toggledOn)
            {
                if (active.Add(type)) effect.OnEquip();
            }
            else
            {
                if (active.Remove(type)) effect.OnUnequip();
            }
        }

        public bool BlocksDefaultFire
        {
            get
            {
                foreach (var type in active)
                    if (registered.TryGetValue(type, out var effect) && effect is IGunFireEffect gun && gun.BlocksDefaultFire)
                        return true;
                return false;
            }
        }

        public int ModifyBulletCount(int count)
        {
            foreach (var type in active)
                if (registered.TryGetValue(type, out var effect) && effect is IGunFireEffect gun)
                    count = gun.ModifyBulletCount(count);
            return count;
        }

        public float ModifyBulletDamageMultiplier(int bulletIndex, float currentMultiplier)
        {
            foreach (var type in active)
                if (registered.TryGetValue(type, out var effect) && effect is IGunFireEffect gun)
                    currentMultiplier = gun.ModifyDamageMultiplier(bulletIndex, currentMultiplier);
            return currentMultiplier;
        }

        public void ModifyBulletHit(BulletHitInfo hit)
        {
            foreach (var type in active)
                if (registered.TryGetValue(type, out var effect) && effect is IBulletHitEffect bulletEffect)
                    bulletEffect.OnBulletHit(hit);
        }

        public void ApplyIncomingDamage(IncomingDamage damage)
        {
            foreach (var effect in damageEffects)
            {
                if (damage.Cancelled) break;
                if (IsEffectActive(effect))
                    effect.OnIncomingDamage(damage);
            }
        }

        public void NotifyDashContact(IDamageable target)
        {
            foreach (var type in active)
                if (registered.TryGetValue(type, out var effect) && effect is IDashEffect dash)
                    dash.OnDashContact(target);
        }

        public IDashEffect FindReplacingDash()
        {
            foreach (var type in active)
                if (registered.TryGetValue(type, out var effect) && effect is IDashEffect dash && dash.ReplacesDash)
                    return dash;
            return null;
        }

        private bool IsEffectActive(IComboEffect effect)
        {
            foreach (var type in active)
                if (registered.TryGetValue(type, out var registeredEffect) && ReferenceEquals(registeredEffect, effect))
                    return true;
            return false;
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            CombosActive.OnComboToggled -= HandleComboToggled;

            foreach (var type in new List<ComboType>(active))
                if (registered.TryGetValue(type, out var effect))
                    effect.OnUnequip();

            active.Clear();
            registered.Clear();
            damageEffects.Clear();
        }
    }
}
