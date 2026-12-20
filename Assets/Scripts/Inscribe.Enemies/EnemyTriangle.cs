using Inscribe.Player;
using Inscribe.Utility;
using UnityEngine;

namespace Inscribe.Enemies
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyTriangle : Enemy
    {
        [SerializeField] private float _attackSpeed;
        [SerializeField] private float _attackCooldown;
        [SerializeField] private float _attackDistance;
        [SerializeField] private float _attackDamage;

        Timer _attackTimer;
        Timer _attackCooldownTimer;

        protected void Awake()
        {
            _normalMoveSpeed = Random.Range(_normalMoveSpeed - 0.5f, _normalMoveSpeed + 0.2f);
            SetInitialStats();
            spriteRenderer = GetComponent<SpriteRenderer>();
            _attackTimer = new Timer();
            _attackCooldownTimer = new Timer(2);
        }

        private void Update()
        {
            _attackTimer.UpdateTimer();
            _attackCooldownTimer.UpdateTimer();
        }

        protected override void FixedUpdate()
        {
            if (DistanceToTarget(playerPosition) > 1 && (_attackTimer.Value > 0 || DistanceToTarget(playerPosition) > followStopDistance))
                MoveTowards(playerPosition, _moveSpeed);
            else
                rb.linearVelocity = Vector3.zero;
            if (DistanceToTarget(playerPosition) < _attackDistance && _attackCooldownTimer.TimeOut())
                Attack();

            transform.RotateTowardsObject2DLerp(PlayerScript.Instance.transform.position, 0, 90);
            if (_attackTimer.TimeOut()) _moveSpeed = _normalMoveSpeed;
        }

        private void Attack()
        {
            _moveSpeed = _attackSpeed;
            _attackTimer.StartTimer(0.2f);
            _attackCooldownTimer.StartTimer(_attackCooldown);
            PlayerScript.Instance.TakeDamage(_attackDamage);
        }
    }
}