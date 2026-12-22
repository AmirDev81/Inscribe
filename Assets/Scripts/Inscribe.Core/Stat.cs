using System;
using System.Collections.Generic;

namespace Inscribe.Core
{
    public class MaxHpStat : Stat
    {
        public static event Action<float> OnMaxHpChanged;

        public MaxHpStat(float baseValue, AllStats statType) : base(baseValue, statType) { }
        public override void AddModifier(StatModifier modifier)
        {
            base.AddModifier(modifier);
            OnMaxHpChanged?.Invoke(Value);
        }
        public override void RemoveModifier(StatModifier modifier)
        {
            base.RemoveModifier(modifier);
            OnMaxHpChanged?.Invoke(Value);
        }
        protected override void Recalculate()
        {
            base.Recalculate();
            OnMaxHpChanged?.Invoke(Value);
        }
    }

    public class Stat
    {
        public AllStats statType;
        public float BaseValue { get; }

        private readonly List<StatModifier> modifiers = new();

        private float cachedValue;
        private bool dirty = true;
        public bool isChanged => dirty;

        public float Value
        {
            get
            {
                if (dirty)
                    Recalculate();
                return cachedValue;
            }
        }
        public Stat(float baseValue, AllStats statType)
        {
            BaseValue = baseValue;
            this.statType = statType;
        }

        public virtual void AddModifier(StatModifier modifier)
        {
            modifiers.Add(modifier);
            dirty = true;
        }

        public virtual void RemoveModifier(StatModifier modifier)
        {
            modifiers.Remove(modifier);
            dirty = true;
        }

        public void MakeDirty()
        {
            dirty = true;
        }

        public virtual void ResetModifiers()
        {
            modifiers.Clear();
            dirty = true;
        }

        protected virtual void Recalculate()
        {
            float value = BaseValue;
            foreach (StatModifier modifier in modifiers)
            {
                value = modifier.Modify(value);
            }
            cachedValue = value;
            dirty = false;
        }

    }
}
