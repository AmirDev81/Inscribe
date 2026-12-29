
using Inscribe.Utility;
using UnityEngine;

namespace Inscribe.Map
{
    public class DoorControl : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private Transform leftPanel;
        [SerializeField] private Transform rightPanel;

        [Header("Movement")]
        [SerializeField] private Vector2 slideDirection = Vector2.right;
        [SerializeField] private float travelDistance = 1.8f;
        [SerializeField] private float duration = 1f;
        [SerializeField] private float passingMargin = 1f;

        public bool IsOpen { get; private set; }
        public bool IsMoving { get; private set; }
        public bool IsOpenOrOpening => IsOpen || (IsMoving && _targetOpen);
        public float PassingMargin => Mathf.Max(0f, passingMargin);

        private Vector3 _leftClosedPosition;
        private Vector3 _rightClosedPosition;

        private Vector3 _leftFromPosition;
        private Vector3 _rightFromPosition;

        private Vector3 _leftToPosition;
        private Vector3 _rightToPosition;

        private bool _closedPositionsSet;
        private bool _targetOpen;

        private Timer _timer;

        private void Awake()
        {
            _timer = new Timer();

            if (leftPanel == null || rightPanel == null)
            {
                Debug.LogError("DoorControl requires both panel references.", this);
                enabled = false;
                return;
            }

            _leftClosedPosition = leftPanel.position;
            _rightClosedPosition = rightPanel.position;
            _closedPositionsSet = true;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                Open();
            }
            if (Input.GetKeyDown(KeyCode.H))
            {
                Close();
            }
            if (!IsMoving) return;

            _timer.UpdateTimer();

            float t = _timer.Value01;

            leftPanel.position = Vector3.Lerp(
                _leftFromPosition,
                _leftToPosition,
                t);

            rightPanel.position = Vector3.Lerp(
                _rightFromPosition,
                _rightToPosition,
                t);

            if (_timer.TimeOut())
            {
                IsMoving = false;
                IsOpen = _targetOpen;

                leftPanel.position = _leftToPosition;
                rightPanel.position = _rightToPosition;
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
            StartMove(IsMoving ? !_targetOpen : !IsOpen);
        }

        private void StartMove(bool toOpen)
        {
            if (!_closedPositionsSet) return;

            Vector3 offset = (Vector3)(
                slideDirection.normalized * travelDistance);

            _leftFromPosition = leftPanel.position;
            _rightFromPosition = rightPanel.position;

            _leftToPosition = toOpen
                ? _leftClosedPosition - offset
                : _leftClosedPosition;

            _rightToPosition = toOpen
                ? _rightClosedPosition + offset
                : _rightClosedPosition;

            _targetOpen = toOpen;
            IsOpen = false;

            _timer.StartTimer(duration);
            IsMoving = true;
        }

        public void SetOpenDirection(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.0001f)
            {
                Debug.LogError(
                    "Door sliding direction cannot be zero.", this);
                return;
            }

            slideDirection = direction.normalized;
        }
    }
}
