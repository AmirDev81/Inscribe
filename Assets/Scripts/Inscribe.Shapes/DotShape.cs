using Inscribe.Core;
using System.Collections.Generic;
using UnityEngine;
namespace Inscribe.Shapes
{
    public class DotShape : Shape
    {
        private readonly PlayerStats stats;

        public DotShape(Texture2D icon, List<ShapeStats> shapeStat, ShapeTypes shapeType, PlayerStats stats)
        {
            type = shapeType;
            Icon = icon;
            this.stats = stats;

            foreach (var s in shapeStat)
            {
                if (s == null || stats == null) continue;

                Stat stat = stats.TargetStat(s.statType);
                if (stat == null)
                {
                    Debug.LogWarning($"[DotShape] Shape {shapeType} references stat {s.statType}, which has no backing stat.", s);
                    continue;
                }

                modifiers.Add(UpgradedStatModifier.GetModifier(stat, s.modifierType, s.amount));
            }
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
            if (stats == null) return;

            int projectileCount = Mathf.Max(1, (int)stats.ProjectileCount.Value);
            while (stats.ProjectileDamagePercent.Count < projectileCount)
                stats.AddProjectile(0f);

            for (int i = 1; i < projectileCount; i++)
                stats.ProjectileDamagePercent[i] = new Stat(amount, AllStats.ProjectileDamagePercent);
        }

        public override void NormalizeStats()
        {
            ApplyDamage(0.2f);
        }
    }
}
