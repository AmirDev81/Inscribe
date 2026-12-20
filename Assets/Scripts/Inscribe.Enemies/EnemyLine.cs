using Inscribe.Player;
using UnityEngine;
using UnityEngine.Accessibility;

namespace Inscribe.Enemies
{
    public class EnemyLine : Enemy
    {
        enum State { Patrol, Extend }
        enum PatrolState { Horizontal,Vertical }
        PatrolState currentPatrolState = PatrolState.Vertical;
        private EnemyStateMachine<State> sm;

        [Header("Patrol")]
        public float patrolHalfExtent = 4f;
        public float extendEverySeconds = 3f;

        [Header("Extend")]
        public float extendDuration = 0.8f;
        public float extendedLength = 6f;
        public float extendDamage = 10f;
        public float extendHitRadius = 0.4f;

        [Header("Beam Visual")]
        [Tooltip("Separate child object for the strike beam. Its local X axis should be its length axis in its base art.")]
        public Transform beamVisual;

        private Vector3 spawnPosition;
        private bool damageDealtThisExtend;
        private bool _returning;
        private bool patrolVertical => currentPatrolState == PatrolState.Vertical;

        private int _armIndex;
        private void Awake()
        {
            SetInitialStats();
            spriteRenderer = GetComponent<SpriteRenderer>();
            spawnPosition = transform.position;

            if (beamVisual != null)
            {
                var scale = beamVisual.localScale;
                scale.x = 1f;
                beamVisual.localScale = scale;
            }

            sm = new EnemyStateMachine<State>();
            sm.Define(State.Patrol,
                enter: () => sm.StateTimer.StartTimer(extendEverySeconds),
                tick: TickPatrol,
                fixedTick: FixedPatrol);
            sm.Define(State.Extend,
                enter: EnterExtend,
                tick: TickExtend,
                fixedTick: () => rb.linearVelocity = Vector2.zero);
            sm.Start(State.Patrol);
        }

        private void Update()
        {
            sm.Tick();
        }

        private new void FixedUpdate()
        {
            sm.FixedTick();
        }

        private void FixedPatrol()
        {
            bool vertical = (_armIndex % 2) == 0;
            int dir = (_armIndex < 2) ? +1 : -1;

            currentPatrolState = vertical ? PatrolState.Vertical : PatrolState.Horizontal;
            transform.rotation = patrolVertical ? Quaternion.identity : Quaternion.Euler(0f, 0f, 90f);

            float spawn = vertical ? spawnPosition.y : spawnPosition.x;
            float pos = vertical ? transform.position.y : transform.position.x;

            float speedDir = _returning ? -dir : dir;
            float v = speedDir * _normalMoveSpeed;
            rb.linearVelocity = vertical ? new Vector2(0f, v) : new Vector2(v, 0f);

            if (!_returning)
            {
                float target = spawn + dir * patrolHalfExtent;
                bool reachedEdge = dir > 0 ? pos >= target : pos <= target;
                if (reachedEdge) _returning = true;
            }
            else
            {
                bool reachedSpawn = dir > 0 ? pos <= spawn : pos >= spawn;
                if (reachedSpawn)
                {
                    Vector2 p = rb.position;
                    if (vertical) p.y = spawnPosition.y;
                    else p.x = spawnPosition.x;
                    rb.position = p;
                    _returning = false;
                    _armIndex = (_armIndex + 1) % 4;
                }
            }
        }

        private void TickPatrol()
        {
            if (sm.StateTimer.Done)
                sm.ChangeState(State.Extend);
        }

        private void EnterExtend()
        {
            sm.StateTimer.StartTimer(extendDuration);
            damageDealtThisExtend = false;


        }

        private void TickExtend()
        {
            float t = sm.StateTimer.Value01;
            float scaleFactor = t < 0.5f ? (t / 0.5f) : (1f - (t - 0.5f) / 0.5f);

            if (beamVisual != null)
            {
                var scale = beamVisual.localScale;
                scale.x = Mathf.Lerp(1, extendedLength, scaleFactor);
                beamVisual.localScale = scale;
            }

            if (!damageDealtThisExtend && t >= 0.5f)
            {
                DealExtendDamage();
                damageDealtThisExtend = true;
            }

            if (sm.StateTimer.Done)
            {
                if (beamVisual != null)
                {
                    var scale = beamVisual.localScale;
                    scale.x = 1;
                    beamVisual.localScale = scale;
                }
                sm.ChangeState(State.Patrol);
            }
        }

        private void DealExtendDamage()
        {
            Vector2 origin = transform.position;
            Vector2 dir = patrolVertical ? Vector2.right : Vector2.up;

            if (DistanceAlongLine(origin, dir, playerPosition) <= extendedLength * 0.5f
                && PerpendicularDistance(origin, dir, playerPosition) <= extendHitRadius)
            {
                PlayerScript.Instance.TakeDamage(extendDamage);
            }
        }

        private float DistanceAlongLine(Vector2 origin, Vector2 dir, Vector2 point)
        {
            return Mathf.Abs(Vector2.Dot(point - origin, dir));
        }

        private float PerpendicularDistance(Vector2 origin, Vector2 dir, Vector2 point)
        {
            Vector2 perp = new Vector2(-dir.y, dir.x);
            return Mathf.Abs(Vector2.Dot(point - origin, perp));
        }
    }
}
