using Inscribe.ComboLogic;
using Inscribe.Core;
using UnityEngine;

namespace Inscribe.Player
{
    public class BulletScript : MonoBehaviour
    {
        private PlayerStats _stats => PlayerStats.Instance;
        private Rigidbody2D _rb;
        private float damageMultiplier = 1;

        public void SetDamageMultiplier(float multiplier)
        {
            damageMultiplier = multiplier;
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        void Update()
        {
            if (Vector2.Distance(PlayerScript.Instance.transform.position, transform.position) > PlayerStats.Instance.Range.Value)
                Destroy(gameObject);
        }

        private void FixedUpdate()
        {
            // Physics forces belong in FixedUpdate; applying them in Update made bullet speed frame-rate dependent.
            if (_rb != null)
                _rb.AddForce(transform.right * _stats.ProjectileSpeed.Value);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("enemy"))
            {
                var stats = _stats;
                bool isCrit = Random.value < stats.CritChance.Value;
                float baseDamage = isCrit ? stats.AttackDamage.Value * stats.CritDamage.Value : stats.AttackDamage.Value;

                var hit = new BulletHitInfo
                {
                    IsCrit = isCrit,
                    BaseDamage = baseDamage,
                    FinalDamage = baseDamage * damageMultiplier,
                    Position = transform.position,
                };

                var combos = PlayerScript.Instance != null ? PlayerScript.Instance.Combos : null;
                if (combos != null)
                    combos.ModifyBulletHit(hit);

                if (hit.Explode)
                    Explode(hit.Position, hit.ExplosionDamage);

                if (collision.TryGetComponent<IDamageable>(out var damageable))
                    damageable.TakeDamage(hit.FinalDamage);

                if (!hit.Pierce)
                    Destroy(gameObject);
            }

            if (collision.CompareTag("block") || collision.CompareTag("wall"))
                Destroy(gameObject);
        }

        public void Explode(Vector2 _point, float damage)
        {
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(_point, 1.5f);

            foreach (Collider2D collider in hitColliders)
            {
                if (!collider.CompareTag("enemy")) continue;
                HitEnemy(collider.gameObject, damage);
            }
        }

        private void HitEnemy(GameObject enemy, float damageAmount)
        {
            if (enemy.TryGetComponent<IDamageable>(out var enemyscript))
                enemyscript.TakeDamage(damageAmount);
        }
    }
}
