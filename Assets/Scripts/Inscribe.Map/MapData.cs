using System;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Map
{
    [CreateAssetMenu(menuName = "Escape/Map")]
    public class MapData : ScriptableObject
    {
        [Serializable]
        public class Placement
        {
            public RoomData room;
            public Vector2Int cell;
        }

        [Serializable]
        public class Link
        {
            public int fromIndex;
            public Direction fromDirection;
            public int toIndex;
            public LockData lockData;
            [Tooltip("If true, the reverse side uses the same lock. If false, reverse side is unlocked.")]
            public bool symmetric = true;

            [Header("Door")]
            public DoorControl doorPrefab;
            public Vector3 doorLocalOffset;
        }

        public float cellSize = 5f;
        public List<Placement> placements = new();
        public List<Link> links = new();
        public GameObject RoomPrefab;

        public bool autoConnectAdjacent = false;
    }
}
