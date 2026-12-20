using System.Collections.Generic;

namespace Inscribe.Core
{
    public abstract class ModifierApplier
    {
        protected readonly List<StatModifier> modifiers = new();
        public virtual void Equip()
        {
            foreach (StatModifier modifier in modifiers)
            {
                modifier.Apply();
            }
        }

        public virtual void Unequip()
        {
            foreach (StatModifier modifier in modifiers)
            {
                modifier.Remove();
            }
        }
    }
}