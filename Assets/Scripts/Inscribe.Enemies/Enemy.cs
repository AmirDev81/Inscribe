using Inscribe.Core;
using Inscribe.Player;
using Inscribe.Utility;
using System.Collections;
using UnityEngine;
using Inscribe.Shapes;

namespace Inscribe.Enemies
{
    public class Enemy : MonoBehaviour, IDamageable
    {
        public RoomEnemySpawner spawner { get; private set; }

        [SerializeField] protected float _normalMoveSpeed;
        [SerializeField] protected float _maxHp;

        protected Vector3 playerPosition => PlayerScript.Instance.transform.position;
        protected float hp, _moveSpeed;
        protected Rigidbody2D rb;
        protected SpriteRenderer spriteRenderer;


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

        protected virtual void SetInitialStats()
        {
            _moveSpeed = _normalMoveSpeed;
            hp = _maxHp;
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }

        public void SetSpawner(RoomEnemySpawner spawner) => this.spawner = spawner;
        protected virtual void ModifyHp(float value)
        {
            hp += value;
            hp = Mathf.Clamp(hp, 0, _maxHp);
            if (hp <= 0f) Die();
        }

        public virtual void Flash()
        {
            if (this == null)
                return;
            StartCoroutine(FlashEnum());
        }
        public IEnumerator FlashEnum()
        {
            if (spriteRenderer == null)
                yield break;
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.08f);
            spriteRenderer.color = Color.white;
        }

        protected virtual void Die()
        {
            spawner?.NotifyEnemyDeath(shapeType, bonusDropChance, transform.position);
            Destroy(gameObject);
            spawner?.IncrementEnemiesDied();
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
            ModifyHp(-damage);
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