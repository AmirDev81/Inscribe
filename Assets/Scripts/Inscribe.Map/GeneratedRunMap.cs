using System;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Map
{
    public enum GeneratedRoomRole
    {
        PhaseEntrance,
        Branch,
        Convergence,
        Boss
    }

    public enum GeneratedRoomType
    {
        Combat,
        Elite,
        Shop,
        Reward,
        Boss
    }

    public enum GeneratedRewardType
    {
        None,
        Shape,
        ActivationRune,
        Shards
    }

    [Serializable]
    public class GeneratedRoomNode
    {
        public int id;
        public int phase;

        public GeneratedRoomRole role;
        public GeneratedRoomType roomType;
        public GeneratedRewardType rewardType;

        public Vector2Int cell;

        public RoomData roomData;
    }

    [Serializable]
    public class GeneratedRoomConnection
    {
        public int fromNodeId;
        public int toNodeId;

        public Direction fromDirection;
    }

    public class GeneratedRunMap
    {
        public int seed;
        public int startNodeId;

        public List<GeneratedRoomNode> nodes = new();
        public List<GeneratedRoomConnection> connections = new();
    }
}