using Inscribe.Player;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.SpiralAttacks
{
    [RequireComponent(typeof(Collider2D))]
    public class OrbitingProjectile : MonoBehaviour
    {
        public enum OrbitState { Orbiting, Recalling, Absorbed }

        [SerializeField] private float _absorbDistance = 0.4f;
        [SerializeField] private float _recallSpeed = 12f;

        private Transform _boss;
        private float _angle;
        private float _radius;
        private float _angularSpeed;
        private float _damage;
        private OrbitState _state = OrbitState.Orbiting;

        public event System.Action<OrbitingProjectile> OnAbsorbed;
        public OrbitState State => _state;

        public void Init(Transform boss, float startAngleDeg, float radius, float angularSpeed, float damage)
        {
            _boss = boss;
            _angle = startAngleDeg;
            _radius = Random.Range(radius, radius + 7);
            _angularSpeed = Random.Range(angularSpeed - 30, angularSpeed + 30);
            _angularSpeed = angularSpeed;
            _damage = damage;
            _state = OrbitState.Orbiting;
            UpdatePosition();
        }

        public void Recall()
        {
            if (_state == OrbitState.Orbiting)
                _state = OrbitState.Recalling;
        }

        private void Update()
        {
            if (_boss == null) return;

            if (_state == OrbitState.Orbiting)
            {
                _angle += _angularSpeed * Time.deltaTime;
                UpdatePosition();
            }
            else if (_state == OrbitState.Recalling)
            {
                Vector3 to = _boss.position;
                transform.position = Vector3.MoveTowards(transform.position, to, _recallSpeed * Time.deltaTime);

                if (Vector3.Distance(transform.position, to) <= _absorbDistance)
                {
                    _state = OrbitState.Absorbed;
                    OnAbsorbed?.Invoke(this);
                }
            }
        }

        private void UpdatePosition()
        {
            float rad = _angle * Mathf.Deg2Rad;
            transform.position = _boss.position + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * _radius;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_state == OrbitState.Absorbed) return;
            if (other.CompareTag("Player"))
                PlayerScript.Instance.TakeDamage(_damage);
        }
    }
}