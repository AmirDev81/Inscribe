using Inscribe.Player;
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
        }

        void Update()
        {
            _rb.AddForce(transform.right * speed);

            if (Vector2.Distance(startPosition, transform.position) > range)
                Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                collision.GetComponent<PlayerScript>().TakeDamage(damage);
                Destroy(gameObject);
            }

            if (collision.CompareTag("wall"))
                Destroy(gameObject);
        }
    }
}