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
            StatData[] statLines = new StatData[shapeStats.Count];
            for (int i = 0; i < statLines.Length; i++)
            {
                statLines[i] = new StatData();
                char plusOrMinues = shapeStats[i].amount > 0 ? '+' : '-';
                char percent = shapeStats[i].modifierType == Core.ModifierType.Percentage ? '%' : ' ';
                string amount = shapeStats[i].modifierType == Core.ModifierType.Percentage
                    ? (shapeStats[i].amount * 100f).ToString()
                    : shapeStats[i].amount.ToString();

                string statName = shapeStats[i].statType.ToString();
                statLines[i].stat += plusOrMinues + amount + percent + " " + statName;
                statLines[i].normalColor = true ?
                    ((shapeStats[i].statType != Core.AllStats.DashCooldown) && (shapeStats[i].statType != Core.AllStats.Firerate)) : false;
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

