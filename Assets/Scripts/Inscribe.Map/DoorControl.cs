using Inscribe.Utility;
using UnityEngine;
namespace Inscribe.Map
{
    public class DoorControl : MonoBehaviour
    {
        private Vector2 slideDirection = Vector2.right;
        [SerializeField] private float travelDistance = 3f;
        [SerializeField] private float duration = 1f;
        [SerializeField] private float passingMargin = 1f;

        [SerializeField] private Transform door;

        public bool IsOpen { get; private set; }
        public bool IsMoving { get; private set; }
        public bool IsOpenOrOpening => IsOpen || (IsMoving && _targetOpen);
        public float PassingMargin => Mathf.Max(0f, passingMargin);

        private Vector3 _fromPos;
        private Vector3 _toPos;
        private Vector3 _closedPos;
        private bool _closedPosSet;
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

        public void Open()
        {
            if (IsMoving)
            {
                if (!_targetOpen) StartMove(true);
                return;
            }
            if (!IsOpen) StartMove(true);
        }

        public void Close()
        {
            if (IsMoving)
            {
                if (_targetOpen) StartMove(false);
                return;
            }
            if (IsOpen) StartMove(false);
        }

        public void Toggle()
        {
            if (IsMoving) StartMove(!_targetOpen);
            else StartMove(!IsOpen);
        }

        private Vector3 Offset()
        {
            return (Vector3)(slideDirection.normalized * travelDistance);
        }

        private void StartMove(bool toOpen)
        {
            if (!_closedPosSet)
            {
                _closedPos = door.position;
                _closedPosSet = true;
            }
            _fromPos = door.position;
            _toPos = toOpen ? _closedPos + Offset() : _closedPos;
            _targetOpen = toOpen;
            IsOpen = false;
            _timer.StartTimer(duration);
            IsMoving = true;
        }

        public void SetOpenDirection(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.0001f)
            {
                Debug.LogError("Door sliding direction cannot be zero.", this);
                return;
            }

            slideDirection = direction.normalized;
        }
    }
}