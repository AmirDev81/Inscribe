using Inscribe.Core;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Shapes
{
    public abstract class Shape
    {
        public ShapeTypes type { get; protected set; }
        public Texture2D Icon { get; protected set; }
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

        public virtual void DoubleStats() { }
        public virtual void NormalizeStats() { }

        public void CheckBounes(bool isInMainSlot)
        {
            foreach (var modifier in modifiers)
            {
                if (isInMainSlot)
                {
                    modifier.DoubleBonus();
                    DoubleStats();
                }
                else
                {
                    modifier.Normalize();
                    NormalizeStats();
                }
            }
        }
    }
}