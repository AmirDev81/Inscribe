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

        private readonly List<Room> spawned = new();
        public IReadOnlyList<Room> Rooms => spawned;
        public Room StartRoom => startRoom;
        private Vector3 CellToWorld(Vector2Int cell)
        {
            float q = cell.x;
            float r = cell.y;
            float spacing = map.cellSize;

            return new Vector3(
                spacing * 0.8660254f * q,
                spacing * (r + q * 0.5f),
                0f
            );
        }
        private void Start() => Build();
        public void Build()
        {
            foreach (Transform c in transform) Destroy(c.gameObject);
            spawned.Clear();

            foreach (var p in map.placements)
            {
                var go = Instantiate(map.RoomPrefab, transform);
                go.transform.localPosition = CellToWorld(p.cell);



                var goRoom = go.GetComponent<Room>();
                goRoom.SetRoomData(p.room);
                spawned.Add(goRoom);
            }


            foreach (var link in map.links)
            {
                if (link.fromIndex >= spawned.Count || link.toIndex >= spawned.Count)
                {
                    Debug.LogError($"MapData '{map.name}': link index out of range.");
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

            if (map.autoConnectAdjacent) AutoConnect();

            startRoom = spawned.Count > 0 ? spawned[0] : null;

            var spawnroom = spawned.Where(r => r.DATA.roomId == 0).FirstOrDefault();
            if (spawnroom != null)
            {
                player.position = spawnroom.transform.position;
            }
            Room.SetCurrentRoom(spawnroom ?? startRoom);
        }
        private void AutoConnect()
        {
            var byCell = new Dictionary<Vector2Int, Room>();
            for (int i = 0; i < map.placements.Count; i++)
                byCell[map.placements[i].cell] = spawned[i];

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
    }
}
