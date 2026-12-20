using UnityEngine;

namespace Inscribe.Map
{
    public class DoorSide : MonoBehaviour
    {
        [SerializeField] private Room room;
        [SerializeField] private Direction direction;
        [SerializeField] private DoorControl door;
        public Room Room => room;
        public Direction Direction => direction;
        public void SetRoom(Room room) => this.room = room;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<IKeyHolder>(out var keyHolder))
                room?.TryMove(direction, keyHolder.HeldKeys, out var r);
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player")) door.Close();
        }
    }
}
