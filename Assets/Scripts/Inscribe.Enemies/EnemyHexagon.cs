using UnityEngine;
using Inscribe.Utility;
namespace Inscribe.Enemies
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class EnemyHexagon : Enemy
    {
        [Header("Stats")]
        public float shieldRotationSpeed = 90f;

        [Range(0f, 1f)] public float shieldDamageMultiplier = 0.1f;

        public float damageMultiplier = 1;

        public Transform shieldVisual;
        public float shieldVisualAngleOffset = 0f;

        float shieldAngle;

        void Awake()
        {
            SetInitialStats();
            spriteRenderer = GetComponent<SpriteRenderer>();
            contactDamageTimer = new Timer();
        }

        void Update()
        {
            RotateShield();
        }

        void RotateShield()
        {
            shieldAngle = Mathf.Repeat(shieldAngle + shieldRotationSpeed * Time.deltaTime, 360f);

            if (shieldVisual != null)
                shieldVisual.rotation = Quaternion.Euler(0f, 0f, shieldAngle + shieldVisualAngleOffset);
        }

        void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.collider.CompareTag("Player"))
                contactDamageTimer.StartTimer(0);
        }

        public override void TakeDamage(float damage)
        {
            ModifyHp(-(damage * damageMultiplier));
            Flash();
            damageMultiplier = 1;
        }
    }
}