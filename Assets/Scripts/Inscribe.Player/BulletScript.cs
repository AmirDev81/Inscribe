using Inscribe.Core;
using UnityEngine;
using Inscribe.ComboLogic;

namespace Inscribe.Player
{
    public class BulletScript : MonoBehaviour
    {
        private PlayerStats _stats => PlayerStats.Instance;
        private Rigidbody2D _rb;
        private float damageMultiplier = 1;

        private bool novaActive => CombosActive.IsActive(ComboType.Nova);
        private bool razorActive => CombosActive.IsActive(ComboType.Razor);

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
            _rb.AddForce(transform.right * _stats.ProjectileSpeed.Value);

            if (Vector2.Distance(PlayerScript.Instance.transform.position, transform.position) > PlayerStats.Instance.Range.Value)
                Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("enemy"))
            {
                bool isCrit = Random.value < _stats.CritChance.Value;

                var damage = !isCrit ? _stats.AttackDamage.Value : _stats.AttackDamage.Value * _stats.CritDamage.Value;

                float razorMultiplier = isCrit && razorActive ? 1.12f : 1f;
                bool pierce = isCrit && razorActive ? true : false;

                if (novaActive && isCrit)
                    Explode(transform.position, damage);

                collision.GetComponent<IDamageable>().TakeDamage(damage * damageMultiplier * razorMultiplier);

                if (!pierce)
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