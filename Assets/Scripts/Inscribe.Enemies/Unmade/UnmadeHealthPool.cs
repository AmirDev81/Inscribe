using System;
using UnityEngine;

namespace Inscribe.Enemies.Unmade
{
    public class UnmadeHealthPool
    {
        public float Max { get; private set; }
        public float Current { get; private set; }
        public float Value01 => Max <= 0f ? 0f : Mathf.Clamp01(Current / Max);
        public bool IsDepleted => Current <= 0f;

        public event Action<UnmadeHealthPool> OnChanged;
        public event Action<UnmadeHealthPool> OnDepleted;

        public UnmadeHealthPool(float max)
        {
            Max = Mathf.Max(1f, max);
            Current = Max;
        }

        public void Reset(float value01)
        {
            Current = Mathf.Clamp01(value01) * Max;
            OnChanged?.Invoke(this);
        }

        public void ApplyDamage(float amount)
        {
            if (amount <= 0f || IsDepleted) return;
            Current = Mathf.Max(0f, Current - amount);
            OnChanged?.Invoke(this);
            if (IsDepleted) OnDepleted?.Invoke(this);
        }
    }
}