using System.Collections.Generic;
using Inscribe.Shapes;
using UnityEngine;

namespace Inscribe.NewRingUI
{
    public static class ShapeDataFactory
    {
        public static ShapeData Create(ShapeTypes type,Texture2D icon, List<ShapeStats> shapeStats,Shape sh)
        {
            string name = type != ShapeTypes.Null ? type.ToString() : "Shape";
            string[] statLines = new string[shapeStats.Count];
            for (int i = 0;i < statLines.Length; i++)
            {
                char plusOrMinues = shapeStats[i].amount > 0 ? '+' : '-';
                string amount = shapeStats[i].amount.ToString();
                char percent = shapeStats[i].modifierType == Core.ModifierType.Percentage? '%' : ' ';
                string statName = shapeStats[i].statType.ToString();
                statLines[i] += plusOrMinues + amount + percent + " " + statName;
            }
            return new ShapeData(name, icon, Color.yellow, statLines,sh);
        }
    }
}

