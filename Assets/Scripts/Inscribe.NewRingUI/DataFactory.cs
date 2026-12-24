using Inscribe.Shapes;
using System.Collections.Generic;
using UnityEngine;
using Inscribe.ComboLogic;
namespace Inscribe.NewRingUI
{
    public static class DataFactory
    {
        public static ShapeData Create(ShapeTypes type, Texture2D icon, List<ShapeStats> shapeStats, Shape sh = null)
        {
            string name = type != ShapeTypes.Null ? type.ToString() : "Shape";
            string[] statLines = new string[shapeStats.Count];
            for (int i = 0; i < statLines.Length; i++)
            {
                char plusOrMinues = shapeStats[i].amount > 0 ? '+' : '-';
                string amount = shapeStats[i].amount.ToString();
                char percent = shapeStats[i].modifierType == Core.ModifierType.Percentage ? '%' : ' ';
                string statName = shapeStats[i].statType.ToString();
                statLines[i] += plusOrMinues + amount + percent + " " + statName;
            }

            return sh != null ? new ShapeData(name, icon, Color.yellow, statLines, sh) : new ShapeData(name, icon, Color.yellow, statLines);
        }
        public static ComboData Create(
            ComboRecipe recipe,
            ShapeData shapeA,
            ShapeData shapeB)
        {
            return new ComboData(
                recipe,
                shapeA,
                shapeB,
                recipe.shortDescription,
                recipe.heading,
                recipe.description
            );
        }
    }
}

