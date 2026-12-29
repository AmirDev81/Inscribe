using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Inscribe.Map
{
    public class MapBuilder : MonoBehaviour
    {
        [SerializeField] private MapData map;
        [SerializeField] private Room startRoom;
        [SerializeField] private Transform player;

        [SerializeField] private bool useGeneratedMap;
        [SerializeField] private GeneratedRoomCatalog generatedRoomCatalog;

        [Header("Generation Settings")]
        [SerializeField] private bool randomizeSeed = true;
        [SerializeField] private int seed = 12345;

        private int currentRunSeed;
        public int CurrentRunSeed => currentRunSeed;

        private MapData runtimeGeneratedMap;

        private readonly List<Room> spawned = new();
        public IReadOnlyList<Room> Rooms => spawned;
        public Room StartRoom => startRoom;
        private Vector3 CellToWorld(Vector2Int cell, float spacing)
        {
            float q = cell.x;
            float r = cell.y;

            return new Vector3(
                spacing * 0.8660254f * q,
                spacing * (r + q * 0.5f),
                0f
            );
        }
        private void Start()
        {
            if (useGeneratedMap)
                BuildGenerated();
            else
                Build();
        }
        public void Build()
        {
            if (map == null)
            {
                Debug.LogError("MapBuilder: No MapData assigned.");
                return;
            }

            int startIndex = map.placements.FindIndex(
                p => p.room != null && p.room.roomId == 0);

            if (startIndex < 0)
                startIndex = 0;

            BuildMap(map, startIndex);
        }
        private void BuildGenerated()
        {
            if (map == null || generatedRoomCatalog == null)
            {
                Debug.LogError(
                    "MapBuilder: Missing MapData template or GeneratedRoomCatalog.");
                return;
            }

            if (map.RoomPrefab == null)
            {
                Debug.LogError("MapBuilder: Room prefab is missing.");
                return;
            }

            if (generatedRoomCatalog.doorPrefab == null)
            {
                Debug.LogError("MapBuilder: Generated door prefab is missing.");
                return;
            }

            currentRunSeed = randomizeSeed ? UnityEngine.Random.Range(1, int.MaxValue) : seed;

            Debug.Log($"Map generated with seed: {currentRunSeed}");

            GeneratedRunMap generated = RunMapGenerator.Generate(currentRunSeed);
            foreach (var node in generated.nodes)
            {
                if (node.role == GeneratedRoomRole.Branch)
                {
                    Debug.Log(
                        $"Phase {node.phase}, Branch {node.id}: {node.roomType}");
                }
            }
            runtimeGeneratedMap = ScriptableObject.CreateInstance<MapData>();

            runtimeGeneratedMap.cellSize = map.cellSize;
            runtimeGeneratedMap.RoomPrefab = map.RoomPrefab;
            runtimeGeneratedMap.autoConnectAdjacent = false;

            var nodeIndices = new Dictionary<int, int>();

            foreach (var node in generated.nodes)
            {
                RoomData roomData = generatedRoomCatalog.Resolve(node);

                if (roomData == null)
                {
                    Debug.LogError(
                        $"MapBuilder: No RoomData assigned for node {node.id}.");
                    Destroy(runtimeGeneratedMap);
                    runtimeGeneratedMap = null;
                    return;
                }

                nodeIndices.Add(node.id, runtimeGeneratedMap.placements.Count);

                runtimeGeneratedMap.placements.Add(
                    new MapData.Placement
                    {
                        room = roomData,
                        cell = node.cell
                    });
            }

            foreach (var connection in generated.connections)
            {
                if (!nodeIndices.TryGetValue(
                        connection.fromNodeId, out int fromIndex) ||
                    !nodeIndices.TryGetValue(
                        connection.toNodeId, out int toIndex))
                {
                    Debug.LogError(
                        "MapBuilder: Generated connection references an unknown node.");

                    Destroy(runtimeGeneratedMap);
                    runtimeGeneratedMap = null;
                    return;
                }

                runtimeGeneratedMap.links.Add(
                    new MapData.Link
                    {
                        fromIndex = fromIndex,
                        fromDirection = connection.fromDirection,
                        toIndex = toIndex,
                        lockData = null,
                        symmetric = false,
                        doorPrefab = generatedRoomCatalog.doorPrefab,
                        doorLocalOffset = Vector3.zero
                    });
            }

            if (!nodeIndices.TryGetValue(
                    generated.startNodeId, out int startIndex))
            {
                Debug.LogError("MapBuilder: Generated start node was not found.");
                Destroy(runtimeGeneratedMap);
                runtimeGeneratedMap = null;
                return;
            }

            BuildMap(runtimeGeneratedMap, startIndex);
        }
        private void AutoConnect(MapData sourceMap)
        {
            var byCell = new Dictionary<Vector2Int, Room>();
            for (int i = 0; i < sourceMap.placements.Count; i++)
                byCell[sourceMap.placements[i].cell] = spawned[i];

            foreach (var (cell, room) in byCell)
            {
                foreach (Direction d in System.Enum.GetValues(typeof(Direction)))
                {
                    var offset = DirToOffset(d);
                    if (!byCell.TryGetValue(cell + offset, out var neighbor)) continue;

                    if (room.GetConnection(d) != null) continue;
                    room.ConnectTwoWay(neighbor, d, null);
                }
            }
        }
        private static Vector2Int DirToOffset(Direction direction) => direction switch
        {
            Direction.North => new Vector2Int(0, 1),
            Direction.NorthEast => new Vector2Int(1, 0),
            Direction.SouthEast => new Vector2Int(1, -1),
            Direction.South => new Vector2Int(0, -1),
            Direction.SouthWest => new Vector2Int(-1, 0),
            Direction.NorthWest => new Vector2Int(-1, 1),
            _ => Vector2Int.zero
        };
        private void SpawnDoorsForLink(MapData.Link link, Room a, Room b)
        {
            if (link.doorPrefab == null) return;

            var aDoorAnchor = a.GetDoorAnchor(link.fromDirection);
            var bDoorAnchor = b.GetDoorAnchor(link.fromDirection.Opposite());

            Vector3 pos = (aDoorAnchor.position + bDoorAnchor.position) * 0.5f;

            Vector2 normal = link.fromDirection.ToVector();

            // Local Y must point toward the connection direction.
            Vector2 tangent = new Vector2(normal.y, -normal.x);

            float angle = Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg;

            Quaternion rot = Quaternion.Euler(0f, 0f, angle);

            var door = Instantiate(
                link.doorPrefab,
                pos + link.doorLocalOffset,
                rot,
                transform);

            door.SetOpenDirection(tangent);

            var doorSides = door.GetComponentsInChildren<DoorSide>();

            int rotationSteps = (int)link.fromDirection;

            foreach (var doorSide in doorSides)
            {
                Direction configuredDirection = (Direction)(
                    ((int)doorSide.Direction + rotationSteps) % 6);

                doorSide.SetDirection(configuredDirection);
                doorSide.SetDoor(door);

                if (configuredDirection == link.fromDirection)
                {
                    doorSide.SetRoom(a);
                    doorSide.SetTransition(a, link.fromDirection);
                }
                else if (configuredDirection == link.fromDirection.Opposite())
                {
                    doorSide.SetRoom(b);
                    doorSide.SetTransition(b, link.fromDirection.Opposite());
                }
                else
                {
                    doorSide.enabled = false;
                }
            }

            a.SetDoor(link.fromDirection, door);
            b.SetDoor(link.fromDirection.Opposite(), door);
        }
        private void BuildMap(MapData sourceMap, int startIndex)
        {
            foreach (Transform child in transform)
                Destroy(child.gameObject);

            spawned.Clear();

            foreach (var placement in sourceMap.placements)
            {
                var go = Instantiate(sourceMap.RoomPrefab, transform);

                go.transform.localPosition = CellToWorld(
                    placement.cell, sourceMap.cellSize);

                var room = go.GetComponent<Room>();
                room.SetRoomData(placement.room);

                spawned.Add(room);
            }

            foreach (var link in sourceMap.links)
            {
                if (link.fromIndex < 0 ||
                    link.fromIndex >= spawned.Count ||
                    link.toIndex < 0 ||
                    link.toIndex >= spawned.Count)
                {
                    Debug.LogError(
                        $"MapData '{sourceMap.name}': link index out of range.");
                    continue;
                }

                var a = spawned[link.fromIndex];
                var b = spawned[link.toIndex];

                a.Connect(b, link.fromDirection, link.lockData);

                if (link.symmetric)
                    b.Connect(a, link.fromDirection.Opposite(), link.lockData);

                a.roomBuilder.Connect(link.fromDirection);
                b.roomBuilder.Connect(link.fromDirection.Opposite());

                SpawnDoorsForLink(link, a, b);
            }

            if (sourceMap.autoConnectAdjacent)
                AutoConnect(sourceMap);

            startRoom = startIndex >= 0 && startIndex < spawned.Count
                ? spawned[startIndex]
                : null;

            if (startRoom == null)
            {
                Debug.LogError("MapBuilder: Could not identify the start room.");
                return;
            }

            if (player != null)
                player.position = startRoom.transform.position;

            Room.SetCurrentRoom(startRoom);
        }


    }
}
