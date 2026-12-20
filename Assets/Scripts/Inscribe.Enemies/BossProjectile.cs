using Inscribe.Player;
using UnityEngine;

namespace Inscribe.Enemies
{
    [RequireComponent(typeof(Collider2D))]
    public class BossProjectile : MonoBehaviour
    {
        public float damage = 10f;
        public float speed = 6f;
        public float lifetime = 5f;
        public GameObject hitVfx;
        public LayerMask hitMask;
        public string playerTag = "Player";

        Vector2 direction;
        float lifeTimer = 0;

        public void Init(Vector2 dir, float spd, float dmg)
        {
            direction = dir.normalized;
            speed = spd;
            damage = dmg;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        void Update()
        {
            transform.position += (Vector3)(direction * speed * Time.deltaTime);

            lifeTimer += Time.deltaTime;
            if (lifeTimer >= lifetime) Destroy(gameObject);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(playerTag))
            {
                PlayerScript.Instance.TakeDamage(damage);
                Destroy(gameObject);
            }

            if (hitVfx != null)
                Instantiate(hitVfx, transform.position, Quaternion.identity);

            if (other.CompareTag("wall"))
                Destroy(gameObject);
        }
    }
}