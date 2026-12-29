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

        private Room transitionSource;
        private Direction transitionDirection;
        private bool hasTransition;
        private Collider2D pendingPlayer;

        public void SetRoom(Room room) => this.room = room;

        public void SetTransition(Room source, Direction travelDirection)
        {
            transitionSource = source;
            transitionDirection = travelDirection;
            hasTransition = source != null;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent<IKeyHolder>(out var keyHolder)) return;

            room?.TryOpen(direction, keyHolder.HeldKeys);
            TryBeginCrossing(other);
        }
        public void SetDirection(Direction direction)
        {
            this.direction = direction;
        }

        public void SetDoor(DoorControl door)
        {
            this.door = door;
        }
        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.TryGetComponent<IKeyHolder>(out var keyHolder)) return;

            if (room != null && (door == null || !door.IsOpenOrOpening))
                room.TryOpen(direction, keyHolder.HeldKeys);

            TryBeginCrossing(other);
        }

        private void Update()
        {
            if (!hasTransition || pendingPlayer == null) return;
            if (door == null || !door.IsOpenOrOpening)
            {
                pendingPlayer = null;
                return;
            }

            if (SignedDistance(pendingPlayer.transform.position, transitionDirection) < door.PassingMargin)
                return;

            if (!pendingPlayer.TryGetComponent<IKeyHolder>(out var keyHolder))
            {
                pendingPlayer = null;
                return;
            }

            if (transitionSource.TryMove(transitionDirection, keyHolder.HeldKeys, out _))
            {
                pendingPlayer = null;
                door.Close();
            }
        }

        private void TryBeginCrossing(Collider2D other)
        {
            if (!hasTransition || pendingPlayer != null) return;
            if (door == null || !door.IsOpenOrOpening) return;
            pendingPlayer = other;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player") || door == null) return;

            if (pendingPlayer == other)
            {
                // Keep tracking if the player is already on the far side of the door;
                // only cancel when they back out to the source side.
                if (SignedDistance(other.transform.position, transitionDirection) > 0f) return;
                pendingPlayer = null;
                door.Close();
                return;
            }

            if (SignedDistance(other.transform.position, direction) <= 0f)
                door.Close();
        }

        private float SignedDistance(Vector3 worldPosition, Direction travelDirection)
        {
            var offset = worldPosition - door.transform.position;
            return Vector2.Dot(offset, travelDirection.ToVector());
        }
    }
}
