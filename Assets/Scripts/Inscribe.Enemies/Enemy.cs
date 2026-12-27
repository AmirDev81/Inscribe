using Inscribe.Core;
using Inscribe.Player;
using Inscribe.Shapes;
using Inscribe.Utility;
using System.Collections;
using UnityEngine;

namespace Inscribe.Enemies
{
    public class Enemy : MonoBehaviour, IDamageable
    {
        public RoomEnemySpawner spawner { get; private set; }

        [SerializeField] protected float _normalMoveSpeed;
        [SerializeField] protected float _minApproachDistance;
        [SerializeField] protected float _maxHp;

        protected Vector3 playerPosition => PlayerScript.Instance.transform.position;
        protected float hp, _moveSpeed;
        protected Rigidbody2D rb;
        [SerializeField] protected SpriteRenderer spriteRenderer;

        private bool isDead;

        [Header("Contact Damage")]
        [SerializeField] protected bool contactDamage;
        [SerializeField] protected float contactDamageAmount = 5f;
        [SerializeField] protected float contactDamageInterval = 0.75f;
        [SerializeField] protected Timer contactDamageTimer = new Timer();

        [Header("Follow Player")]
        [SerializeField] protected bool followPlayer;
        [SerializeField] protected float followStopDistance = 1f;

        [Header("Shape Drop")]
        public ShapeTypes shapeType;
        [Range(0f, 1f)] public float bonusDropChance = 0.15f;

        private Color originalColor;

        protected virtual void SetInitialStats()
        {
            _moveSpeed = _normalMoveSpeed;
            hp = _maxHp;
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            originalColor = spriteRenderer.color;
        }

        public void SetSpawner(RoomEnemySpawner spawner) => this.spawner = spawner;
        protected virtual void ModifyHp(float value)
        {
            if (isDead) return;

            hp = Mathf.Clamp(hp + value, 0, _maxHp);
            if (hp <= 0f)
            {
                isDead = true;
                Die();
            }
        }

        public virtual void Flash() => StartCoroutine(FlashEnum());

        public IEnumerator FlashEnum()
        {
            if (spriteRenderer == null)
                yield break;
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.08f);
            spriteRenderer.color = originalColor;
        }

        protected virtual void Die()
        {
            spawner?.NotifyEnemyDeath(shapeType, bonusDropChance, transform.position);
            spawner?.IncrementEnemiesDied();
            Destroy(gameObject);
        }

        protected float DistanceToTarget(Vector2 target) => Vector2.Distance(transform.position, target);

        protected void MoveTowards(Vector2 target, float _moveSpeed)
        {
            Vector2 direction = (target - (Vector2)transform.position).normalized;
            rb.linearVelocity = direction * _moveSpeed;
        }

        protected virtual void TickFollowPlayer()
        {
            if (!followPlayer) return;

            if (DistanceToTarget(playerPosition) > followStopDistance)
                MoveTowards(playerPosition, _normalMoveSpeed);
            else
                rb.linearVelocity = Vector2.zero;
        }

        protected virtual void FixedUpdate()
        {
            TickFollowPlayer();
        }

        public virtual void TakeDamage(float damage)
        {
            if (isDead) return;

            ModifyHp(-damage);
            if (!isDead)
                Flash();
        }

        protected virtual void OnTriggerStay2D(Collider2D collider)
        {
            if (collider.CompareTag("Player") && contactDamage)
            {
                contactDamageTimer.UpdateTimer();
                if (!contactDamageTimer.Done) return;
                contactDamageTimer.StartTimer(contactDamageInterval);
                var dmg = collider.GetComponentInParent<IDamageable>();
                dmg?.TakeDamage(contactDamageAmount);
            }
        }
    }
}
