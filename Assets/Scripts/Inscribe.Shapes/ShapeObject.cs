using Inscribe.Core;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Shapes
{
    public class ShapeObject : Shape
    {
        public ShapeObject(Sprite icon, List<ShapeStats> shapeStat, ShapeTypes shapeType)
        {
            type = shapeType;
            Icon = icon;

            foreach (var s in shapeStat)
                modifiers.Add(UpgradedStatModifier.GetModifier(PlayerStats.Instance.TargetStat(s.statType), s.modifierType, s.amount));
        }

        public override void Equip()
        {
            base.Equip();
            if (type == ShapeTypes.Hexagon)
                PlayerStats.Instance.UpdateHpRegen();
        }
    }
}