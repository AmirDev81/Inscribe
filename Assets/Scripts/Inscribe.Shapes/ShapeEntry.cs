using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Shapes
{
    [System.Serializable]
    public class ShapeEntry
    {
        public ShapeTypes shapeType;
        public GameObject pickupPrefab;
        public GameObject enemyPrefab;
        [Range(1, 5)] public int enemyTier;
        [Range(0, 10)] public int phase;
        public int groupMin = 1;
        public int groupMax = 1;
        public List<ShapeStats> shapeStats;
        public Texture2D icon;
        public int price;
        public int unlockStep;
    }
}