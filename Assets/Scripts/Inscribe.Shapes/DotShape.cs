using Inscribe.Core;
using System.Collections.Generic;
using UnityEngine;
namespace Inscribe.Shapes
{
    public class DotShape : Shape
    {
        public DotShape(Sprite icon, List<ShapeStats> shapeStat, ShapeTypes shapeType)
        {
            type = shapeType;
            Icon = icon;
            foreach (var s in shapeStat)
                modifiers.Add(UpgradedStatModifier.GetModifier(PlayerStats.Instance.TargetStat(s.statType), s.modifierType, s.amount));
        }

        public override void DoubleStats()
        {
            ApplyDamage(0.4f);
        }

        public override void Equip()
        {
            base.Equip();
            ApplyDamage(0.2f);
        }
        public override void Unequip()
        {
            base.Unequip();
        }

        public void ApplyDamage(float amount)
        {
            var diff = PlayerStats.Instance.ProjectileDamagePercent.Count - PlayerStats.Instance.ProjectileCount.Value;
            if (diff < 0)
            {
                for (int i = 0; i < -diff; i++)
                    PlayerStats.Instance.AddProjectile(0);
            }

            for (int i = 1; i < PlayerStats.Instance.ProjectileCount.Value; i++)
            {
                PlayerStats.Instance.ProjectileDamagePercent[i] = new Stat(amount, AllStats.ProjectileDamagePercent);
            }
        }

        public override void NormalizeStats()
        {
            ApplyDamage(0.2f);
        }
    }
}