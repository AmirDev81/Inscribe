using Inscribe.Player;
using UnityEngine;
using Inscribe.Utility;
namespace Inscribe.Enemies
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemySquare : Enemy
    {
        [Header("Ranges")]
        public float retreatRange = 2f;
        public float retreatOvershoot = 1f;

        [Header("Movement")]
        public float approachSpeed = 3.5f;
        public float retreatSpeed = 5f;
        public float turnSpeed = 0.5f;
        public float arrivalThreshold = 0.1f;

        [Header("Combat")]
        public float fireRate = 2f;
        public float rotationTolerance = 10f;
        public GameObject bulletPrefab;

        [Header("References")]
        private Transform player => PlayerScript.Instance.transform;
        public LayerMask obstacleMask;
        public LayerMask lineOfSightMask;

        [Header("Sprite Orientation")]
        public float spriteForwardAngleOffset = 0f;

        enum State { Approaching, Shooting, Retreating }
        private EnemyStateMachine<State> sm;

        Vector2 retreatTarget;
        float fireTimer;

        void Awake()
        {
            SetInitialStats();
            spriteRenderer = GetComponent<SpriteRenderer>();

            sm = new EnemyStateMachine<State>();
            sm.Define(State.Approaching,
                tick: () => TickApproach(DistanceToTarget(playerPosition)),
                fixedTick: () => MoveTowards(player.position, approachSpeed));
            sm.Define(State.Shooting,
                enter: () => rb.linearVelocity = Vector2.zero,
                tick: () => TickShoot(DistanceToTarget(playerPosition)),
                fixedTick: () => rb.linearVelocity = Vector2.zero);
            sm.Define(State.Retreating,
                enter: PickRetreatTarget,
                tick: () => TickRetreat(DistanceToTarget(playerPosition)),
                fixedTick: () =>
                {
                    if (DistanceToTarget(retreatTarget) > arrivalThreshold)
                        MoveTowards(retreatTarget, retreatSpeed);
                    else
                        rb.linearVelocity = Vector2.zero;
                });
            sm.Start(State.Approaching);
        }

        void Update()
        {
            FacePlayer();
            sm.Tick();
        }

        new void FixedUpdate()
        {
            sm.FixedTick();
        }

        void TickApproach(float dist)
        {
            if (dist < retreatRange) { sm.ChangeState(State.Retreating); return; }
            if (dist <= followStopDistance) { sm.ChangeState(State.Shooting); return; }
        }

        void TickShoot(float dist)
        {
            if (dist < retreatRange) { sm.ChangeState(State.Retreating); return; }
            if (dist > followStopDistance + 0.75f) { sm.ChangeState(State.Approaching); return; }

            TryShoot();
        }

        void TickRetreat(float dist)
        {
            if (dist >= followStopDistance && sm.TimeInState > 0.1f)
            {
                sm.ChangeState(State.Shooting);
                return;
            }

            if (DistanceToTarget(retreatTarget) <= arrivalThreshold)
            {
                PickRetreatTarget();
            }
        }

        void PickRetreatTarget()
        {
            Vector2 away = (Vector2)transform.position - (Vector2)player.position;

            if (away.sqrMagnitude < 0.0001f)
                away = -player.up;
            away.Normalize();

            float desired = followStopDistance + retreatOvershoot;

            float[] angles = { 0f, 30f, -30f, 60f, -60f, 90f, -90f, 120f, -120f, 150f, -150f, 180f };

            foreach (float angle in angles)
            {
                Vector2 dir = Quaternion.Euler(0f, 0f, angle) * away;
                Vector2 candidate = (Vector2)player.position + dir * desired;

                if (IsPositionValid(candidate))
                {
                    retreatTarget = candidate;
                    return;
                }
            }

            retreatTarget = (Vector2)transform.position + away * desired;
        }

        bool IsPositionValid(Vector2 pos)
        {
            if (Physics2D.OverlapCircle(pos, 0.5f, obstacleMask) != null)
                return false;

            if (Physics2D.Linecast(transform.position, pos, obstacleMask))
                return false;

            return true;
        }

        void FacePlayer() => transform.RotateTowardsObject2DLerp(player.position, 1 / turnSpeed, 0);

        void TryShoot()
        {
            fireTimer -= Time.deltaTime;
            if (fireTimer > 0f) return;

            var toPlayer = playerPosition - transform.position;
            float angleDiff = transform.RotationAngle(player);
            if (angleDiff > rotationTolerance) return;

            if (lineOfSightMask.value != 0)
            {
                RaycastHit2D hit = Physics2D.Raycast(transform.position, toPlayer.normalized, toPlayer.magnitude, lineOfSightMask);
                if (hit.collider != null) return;
            }

            fireTimer = 1f / fireRate;
            Fire();
        }

        void Fire() => Instantiate(bulletPrefab, transform.position, transform.rotation);
    }
}