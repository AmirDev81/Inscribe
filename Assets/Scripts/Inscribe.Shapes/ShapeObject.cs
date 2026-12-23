using Inscribe.Core;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Shapes
{
    public class ShapeObject : Shape
    {
        public ShapeObject(Texture2D icon, List<ShapeStats> shapeStat, ShapeTypes shapeType, PlayerStats stats)
        {
            type = shapeType;
            Icon = icon;

            foreach (var s in shapeStat)
            {
                if (s == null || stats == null) continue;

                Stat stat = stats.TargetStat(s.statType);
                if (stat == null)
                {
                    Debug.LogWarning($"[ShapeObject] Shape {shapeType} references stat {s.statType}, which has no backing stat.", s);
                    continue;
                }

                modifiers.Add(UpgradedStatModifier.GetModifier(stat, s.modifierType, s.amount));
            }
        }

        public override void Equip()
        {
            base.Equip();
            if (type == ShapeTypes.Hexagon)
                PlayerStats.Instance.UpdateHpRegen();
        }
    }
}
