using System.Collections.Generic;
using UnityEngine;
using Inscribe.Utility;
using System.Collections;

namespace Inscribe.Map
{
    public class Room : MonoBehaviour
    {
        public static Room CurrentRoom { get; private set; }
        public static void SetCurrentRoom(Room room) => CurrentRoom = room;
        public RoomBuilder roomBuilder;
        public int Id => data.roomId;
        public DoorControl GetDoor(Direction d) => doors[(int)d];

        private RoomData data;

        public RoomData DATA => data;

        [SerializeField] private DoorControl[] doors = new DoorControl[4];
        [SerializeField] private Connection[] connections = new Connection[4];
        private readonly List<RoomBehavior> behaviors = new();
        [SerializeField] private Transform[] doorAnchors = new Transform[4]; // [N,E,S,W]

        private void AddBehaviors()
        {
            foreach (var b in data.behaviors)
                if (b != null) behaviors.Add(Instantiate(b));
        }

        private void Awake()
        {
            roomBuilder = GetComponent<RoomBuilder>();
        }

        public void SetRoomData(RoomData data)
        {
            this.data = data;
            AddBehaviors();
        }

        private void Update()
        {

            foreach (var b in behaviors) b.OnTick(this, Time.deltaTime);
        }
        public bool TryOpen(Direction d, IReadOnlyCollection<KeyData> held)
        {
            var c = connections[(int)d];
            if (c == null || c.room == null) return false;
            if (CurrentRoom != null && CurrentRoom != this) return false;
            if (!c.TryUnlock(held)) return false;
            var door = GetDoor(d);
            if (door != null) door.Open();
            return true;
        }

        public bool TryMove(Direction d, IReadOnlyCollection<KeyData> held, out Room dest)
        {
            dest = null;
            var c = connections[(int)d];
            if (c == null || c.room == null) return false;
            if (CurrentRoom != null && CurrentRoom != this) return false;
            if (!c.TryUnlock(held)) return false;
            var door = GetDoor(d);
            if (door != null && !door.IsOpen) door.Open();
            dest = c.room;
            if(CurrentRoom)
                StartCoroutine(CurrentRoom.Exit());
            CurrentRoom = dest;
            StartCoroutine(dest.Enter());
            return true;
        }

        public Connection GetConnection(Direction d) => connections[(int)d];

        public void Connect(Room other, Direction d, LockData lockData = null)
        {
            connections[(int)d] = new Connection { room = other, lockData = lockData };
        }

        public void ConnectTwoWay(Room other, Direction d, LockData lockData = null)
        {
            Connect(other, d, lockData);
            other.Connect(this, d.Opposite(), lockData);
        }

        public IEnumerator Enter()
        {
            foreach (var b in behaviors)
            {
                yield return new WaitForSeconds(b.EnterDelay);
                b.OnEnter(this);
            }
        }

        public IEnumerator Exit()
        {
            foreach (var b in behaviors)
            {
                yield return new WaitForSeconds(b.ExitDelay);
                b.OnExit(this);
            }
        }

        public Transform GetDoorAnchor(Direction d) => doorAnchors[(int)d];
        public void SetDoor(Direction d, DoorControl door) => doors[(int)d] = door;
    }
}
