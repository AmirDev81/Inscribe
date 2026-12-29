using System;
using System.Collections.Generic;

namespace Inscribe.Map
{
    public static class RunMapGenerator
    {
        private const int PhaseCount = 3;

        private static readonly GeneratedRoomType[] BranchTypes =
        {
            GeneratedRoomType.Combat,
            GeneratedRoomType.Elite,
            GeneratedRoomType.Shop,
            GeneratedRoomType.Reward
        };

        public static GeneratedRunMap Generate(int seed)
        {
            var map = new GeneratedRunMap
            {
                seed = seed,
                startNodeId = 0
            };

            var random = new Random(seed);

            for (int phase = 0; phase < PhaseCount; phase++)
            {
                AddPhase(map, phase, random);
            }

            ConnectPhases(map);
            Validate(map);

            return map;
        }

        private static void AddPhase(
            GeneratedRunMap map,
            int phase,
            Random random)
        {
            int baseQ = phase * 3;
            int baseR = phase;

            int id = phase * 5;

            AddNode(map, id, phase + 1,
                GeneratedRoomRole.PhaseEntrance,
                GeneratedRoomType.Combat,
                GeneratedRewardType.None,
                baseQ, baseR);

            var branchTypes = GetBranchTypes(random);

            AddNode(map, id + 1, phase + 1,
                GeneratedRoomRole.Branch,
                branchTypes[0],
                GetRewardType(branchTypes[0]),
                baseQ + 1, baseR);

            AddNode(map, id + 2, phase + 1,
                GeneratedRoomRole.Branch,
                branchTypes[1],
                GetRewardType(branchTypes[1]),
                baseQ, baseR + 1);

            AddNode(map, id + 3, phase + 1,
                GeneratedRoomRole.Convergence,
                GeneratedRoomType.Combat,
                GeneratedRewardType.None,
                baseQ + 1, baseR + 1);

            AddNode(map, id + 4, phase + 1,
                GeneratedRoomRole.Boss,
                GeneratedRoomType.Boss,
                GeneratedRewardType.None,
                baseQ + 2, baseR + 1);

            AddConnection(map, id, id + 1);
            AddConnection(map, id, id + 2);

            AddConnection(map, id + 1, id + 3);
            AddConnection(map, id + 2, id + 3);

            AddConnection(map, id + 3, id + 4);
        }

        private static void ConnectPhases(GeneratedRunMap map)
        {
            AddConnection(map, 4, 5);
            AddConnection(map, 9, 10);
        }

        private static void AddNode(
            GeneratedRunMap map,
            int id,
            int phase,
            GeneratedRoomRole role,
            GeneratedRoomType roomType,
            GeneratedRewardType rewardType,
            int q,
            int r)
        {
            map.nodes.Add(new GeneratedRoomNode
            {
                id = id,
                phase = phase,
                role = role,
                roomType = roomType,
                rewardType = rewardType,
                cell = new UnityEngine.Vector2Int(q, r),
                roomData = null
            });
        }

        private static void AddConnection(
            GeneratedRunMap map,
            int fromId,
            int toId)
        {
            var from = map.nodes[fromId];
            var to = map.nodes[toId];

            var delta = to.cell - from.cell;

            Direction direction = delta switch
            {
                { x: 0, y: 1 } => Direction.North,
                { x: 1, y: 0 } => Direction.NorthEast,
                { x: 1, y: -1 } => Direction.SouthEast,
                { x: 0, y: -1 } => Direction.South,
                { x: -1, y: 0 } => Direction.SouthWest,
                { x: -1, y: 1 } => Direction.NorthWest,
                _ => throw new InvalidOperationException(
                    $"Invalid room connection: {fromId} -> {toId}")
            };

            map.connections.Add(new GeneratedRoomConnection
            {
                fromNodeId = fromId,
                toNodeId = toId,
                fromDirection = direction
            });
        }

        private static GeneratedRoomType[] GetBranchTypes(Random random)
        {
            int first = random.Next(BranchTypes.Length);
            int second;

            do
            {
                second = random.Next(BranchTypes.Length);
            }
            while (second == first);

            return new[]
            {
                BranchTypes[first],
                BranchTypes[second]
            };
        }

        private static GeneratedRewardType GetRewardType(
            GeneratedRoomType roomType)
        {
            return roomType switch
            {
                GeneratedRoomType.Combat =>
                    GeneratedRewardType.Shape,

                GeneratedRoomType.Elite =>
                    GeneratedRewardType.Shape,

                GeneratedRoomType.Shop =>
                    GeneratedRewardType.Shards,

                GeneratedRoomType.Reward =>
                    GeneratedRewardType.ActivationRune,

                _ => GeneratedRewardType.None
            };
        }

        private static void Validate(GeneratedRunMap map)
        {
            if (map.nodes.Count != 15)
                throw new InvalidOperationException(
                    "Generated map must contain 15 nodes.");

            if (map.connections.Count != 17)
                throw new InvalidOperationException(
                    "Generated map must contain 17 connections.");

            var occupiedCells = new HashSet<UnityEngine.Vector2Int>();

            foreach (var node in map.nodes)
            {
                if (!occupiedCells.Add(node.cell))
                    throw new InvalidOperationException(
                        $"Duplicate room position at {node.cell}.");
            }

            foreach (var connection in map.connections)
            {
                if (connection.fromNodeId == connection.toNodeId)
                    throw new InvalidOperationException(
                        "A room cannot connect to itself.");

                bool reverseExists = map.connections.Exists(c =>
                    c.fromNodeId == connection.toNodeId &&
                    c.toNodeId == connection.fromNodeId);

                if (reverseExists)
                    throw new InvalidOperationException(
                        "Generated connections must be one-way.");
            }

            var visited = new HashSet<int>();
            var queue = new Queue<int>();

            queue.Enqueue(map.startNodeId);
            visited.Add(map.startNodeId);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                foreach (var connection in map.connections)
                {
                    if (connection.fromNodeId != current)
                        continue;

                    if (visited.Add(connection.toNodeId))
                        queue.Enqueue(connection.toNodeId);
                }
            }

            if (visited.Count != map.nodes.Count)
                throw new InvalidOperationException(
                    "Some generated rooms are unreachable.");
        }
    }
}