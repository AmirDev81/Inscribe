using Inscribe.Core;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Shapes
{
    public static class ShapeFactory
    {
        public static Shape Create(ShapeTypes type, Texture2D icon, List<ShapeStats> shapeStats, PlayerStats stats)
        {
            return type switch
            {
                ShapeTypes.Dot => new DotShape(icon, shapeStats, type, stats),
                _ => new ShapeObject(icon, shapeStats, type, stats)
            };
        }
    }
}
