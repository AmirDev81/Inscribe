using UnityEngine;
using Inscribe.Utility;
namespace Inscribe.Map
{
    public class DoorControl : MonoBehaviour
    {
        [SerializeField] private Direction direction;
        [SerializeField] private float travelDistance = 3f;
        [SerializeField] private float duration = 1f;

        [SerializeField] private Transform door;

        public bool IsOpen { get; private set; }
        public bool IsMoving { get; private set; }

        private Vector3 _fromPos;
        private Vector3 _toPos;
        private bool _targetOpen;
        private Timer _timer;

        private void Awake()
        {
            _timer = new Timer();
            _fromPos = _toPos = door.position;
        }

        private void Update()
        {
            if (!IsMoving) return;

            _timer.UpdateTimer();
            door.position = Vector3.Lerp(_fromPos, _toPos, _timer.Value01);

            if (_timer.TimeOut())
            {
                IsMoving = false;
                IsOpen = _targetOpen;
                door.position = _toPos;
            }
        }

        public void Open() { if (!IsMoving && !IsOpen) StartMove(true); }
        public void Close() { if (!IsMoving && IsOpen) StartMove(false); }
        public void Toggle() { if (!IsMoving) StartMove(!IsOpen); }

        private Vector3 Offset() => direction switch
        {
            Direction.Up => Vector3.up * travelDistance,
            Direction.Down => Vector3.down * travelDistance,
            Direction.Left => Vector3.left * travelDistance,
            Direction.Right => Vector3.right * travelDistance,
            _ => Vector3.zero,
        };

        private void StartMove(bool toOpen)
        {
            _fromPos = door.position;
            _toPos = _fromPos + (toOpen ? Offset() : -Offset());
            _targetOpen = toOpen;
            _timer.StartTimer(duration);
            IsMoving = true;
        }

        public void SetOpenDirection(Direction d) => direction = d;
    }
}