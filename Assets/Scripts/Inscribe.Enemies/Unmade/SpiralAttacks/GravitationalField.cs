using Inscribe.Player;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.SpiralAttacks
{
    [DefaultExecutionOrder(100)]
    public class GravitationalField : MonoBehaviour
    {
        private Vector2 _source;
        private float _strength; // m/s velocity offset per FixedUpdate
        private bool _isPull;
        private float _duration;
        private float _timer;
        private bool _ended;

        private Rigidbody2D _playerRb;

        public event System.Action OnExpired;

        public void Init(Vector2 source, float strength, bool isPull, float duration)
        {
            _source = source;
            _strength = strength;
            _isPull = isPull;
            _duration = duration;
            _timer = duration;
            transform.position = source;
        }

        private void Start()
        {
            _playerRb = PlayerScript.Instance != null
                ? PlayerScript.Instance.GetComponent<Rigidbody2D>()
                : null;
        }

        private void FixedUpdate()
        {
            if (_playerRb == null || _ended) return;

            Vector2 towardSource = _source - _playerRb.position;
            if (towardSource.sqrMagnitude < 0.0001f) return;

            Vector2 dir = _isPull ? towardSource.normalized : -towardSource.normalized;
            _playerRb.linearVelocity += dir * _strength;
        }

        private void Update()
        {
            if (_ended) return;
            _timer -= Time.deltaTime;
            if (_timer <= 0f) Expire();
        }

        private void Expire()
        {
            if (_ended) return;
            _ended = true;
            OnExpired?.Invoke();
            if (gameObject != null) Destroy(gameObject);
        }
    }
}