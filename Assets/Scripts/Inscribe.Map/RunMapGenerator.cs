
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Map
{
    public static class RunMapGenerator
    {
        private const int PhaseCount = 3;
        private const int NodesPerPhase = 5;

        private static readonly GeneratedRoomType[] BranchTypes =
        {
            GeneratedRoomType.Combat,
            GeneratedRoomType.Elite,
            GeneratedRoomType.Shop,
            GeneratedRoomType.Reward
        };

        private static readonly Vector2Int[] PhaseCells =
        {
            new Vector2Int(0, 0), // Entrance
            new Vector2Int(1, 0), // Branch A
            new Vector2Int(0, 1), // Branch B
            new Vector2Int(1, 1), // Convergence
            new Vector2Int(2, 1)  // Boss
        };

        private struct PhasePlacement
        {
            public Vector2Int origin;
            public int rotation;

            public PhasePlacement(Vector2Int origin, int rotation)
            {
                this.origin = origin;
                this.rotation = rotation;
            }
        }

        public static GeneratedRunMap Generate(int seed)
        {
            var map = new GeneratedRunMap
            {
                seed = seed,
                startNodeId = 0
            };

            var random = new System.Random(seed);

            for (int phase = 0; phase < PhaseCount; phase++)
            {
                PhasePlacement placement;

                if (phase == 0)
                {
                    placement = new PhasePlacement(
                        Vector2Int.zero,
                        random.Next(6));
                }
                else
                {
                    Vector2Int previousBoss =
                        map.nodes[phase * NodesPerPhase - 1].cell;

                    placement = FindPhasePlacement(
                        map,
                        previousBoss,
                        random);
                }

                AddPhase(map, phase, random, placement);
            }

            ConnectPhases(map);
            Validate(map);

            return map;
        }

        private static void AddPhase(
            GeneratedRunMap map,
            int phase,
            System.Random random,
            PhasePlacement placement)
        {
            int id = phase * NodesPerPhase;

            AddNode(map, id, phase + 1,
                GeneratedRoomRole.PhaseEntrance,
                GeneratedRoomType.Combat,
                GeneratedRewardType.None,
                GetPosition(placement, 0));

            var branchTypes = GetBranchTypes(random);

            AddNode(map, id + 1, phase + 1,
                GeneratedRoomRole.Branch,
                branchTypes[0],
                GetRewardType(branchTypes[0]),
                GetPosition(placement, 1));

            AddNode(map, id + 2, phase + 1,
                GeneratedRoomRole.Branch,
                branchTypes[1],
                GetRewardType(branchTypes[1]),
                GetPosition(placement, 2));

            AddNode(map, id + 3, phase + 1,
                GeneratedRoomRole.Convergence,
                GeneratedRoomType.Combat,
                GeneratedRewardType.None,
                GetPosition(placement, 3));

            AddNode(map, id + 4, phase + 1,
                GeneratedRoomRole.Boss,
                GeneratedRoomType.Boss,
                GeneratedRewardType.None,
                GetPosition(placement, 4));

            AddConnection(map, id, id + 1);
            AddConnection(map, id, id + 2);

            AddConnection(map, id + 1, id + 3);
            AddConnection(map, id + 2, id + 3);

            AddConnection(map, id + 3, id + 4);
        }

        private static PhasePlacement FindPhasePlacement(
            GeneratedRunMap map,
            Vector2Int previousBoss,
            System.Random random)
        {
            var occupiedCells = new HashSet<Vector2Int>();

            foreach (var node in map.nodes)
                occupiedCells.Add(node.cell);

            var validPlacements = new List<PhasePlacement>();

            for (int direction = 0; direction < 6; direction++)
            {
                Vector2Int origin =
                    previousBoss + DirectionToOffset((Direction)direction);

                for (int rotation = 0; rotation < 6; rotation++)
                {
                    var candidate = new PhasePlacement(origin, rotation);

                    if (IsPlacementValid(candidate, occupiedCells))
                        validPlacements.Add(candidate);
                }
            }

            if (validPlacements.Count == 0)
            {
                throw new InvalidOperationException(
                    "Could not find a valid position for the next phase.");
            }

            return validPlacements[
                random.Next(validPlacements.Count)];
        }

        private static bool IsPlacementValid(
            PhasePlacement placement,
            HashSet<Vector2Int> occupiedCells)
        {
            foreach (var localCell in PhaseCells)
            {
                Vector2Int worldCell =
                    placement.origin +
                    RotateAxial(localCell, placement.rotation);

                if (occupiedCells.Contains(worldCell))
                    return false;
            }

            return true;
        }

        private static Vector2Int GetPosition(
            PhasePlacement placement,
            int cellIndex)
        {
            return placement.origin +
                   RotateAxial(PhaseCells[cellIndex], placement.rotation);
        }

        private static Vector2Int RotateAxial(
            Vector2Int cell,
            int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                cell = new Vector2Int(
                    -cell.y,
                    cell.x + cell.y);
            }

            return cell;
        }

        private static Vector2Int DirectionToOffset(Direction direction)
        {
            return direction switch
            {
                Direction.North => new Vector2Int(0, 1),
                Direction.NorthEast => new Vector2Int(1, 0),
                Direction.SouthEast => new Vector2Int(1, -1),
                Direction.South => new Vector2Int(0, -1),
                Direction.SouthWest => new Vector2Int(-1, 0),
                Direction.NorthWest => new Vector2Int(-1, 1),
                _ => Vector2Int.zero
            };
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
            Vector2Int cell)
        {
            map.nodes.Add(new GeneratedRoomNode
            {
                id = id,
                phase = phase,
                role = role,
                roomType = roomType,
                rewardType = rewardType,
                cell = cell,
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

        private static GeneratedRoomType[] GetBranchTypes(
            System.Random random)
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

            var occupiedCells = new HashSet<Vector2Int>();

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
