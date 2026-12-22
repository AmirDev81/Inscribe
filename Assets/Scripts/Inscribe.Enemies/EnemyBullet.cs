using Inscribe.Core;
using UnityEngine;

namespace Inscribe.Enemies
{
    public class EnemyBullet : MonoBehaviour
    {
        public float speed;
        public float damage;
        public float range;
        public Rigidbody2D _rb;

        public Vector3 startPosition;


        public void SetDamage(float damage)
        {
            this.damage = damage;
        }

        public void SetRange(float range)
        {
            this.range = range;
        }


        private void Start()
        {
            startPosition = transform.position;

            if (_rb == null) _rb = GetComponent<Rigidbody2D>();
        }

        void Update()
        {
            if (Vector2.Distance(startPosition, transform.position) > range)
                Destroy(gameObject);
        }

        private void FixedUpdate()
        {
            // Physics forces belong in FixedUpdate; applying them in Update made bullet speed frame-rate dependent.
            if (_rb != null)
                _rb.AddForce(transform.right * speed);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                if (collision.TryGetComponent<IDamageable>(out var target))
                    target.TakeDamage(damage);
                Destroy(gameObject);
            }

            if (collision.CompareTag("wall"))
                Destroy(gameObject);
        }
    }
}
