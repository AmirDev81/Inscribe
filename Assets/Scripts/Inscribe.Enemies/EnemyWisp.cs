using UnityEngine;

namespace Inscribe.Enemies
{
    public class EnemyWisp : Enemy
    {
        enum State { Vulnerable, Evasive }
        private EnemyStateMachine<State> sm;

        [Header("Wisp")]
        public float vulnerableDuration = 2f;
        public float evasiveDuration = 1.5f;

        [Header("Movement")]
        public float wobbleFrequency = 3f;
        public float wobbleAmplitude = 1.5f;

        [Header("Visuals")]
        public float flickerSpeed = 12f;
        public float evasiveMinAlpha = 0.15f;
        public float evasiveMaxAlpha = 0.5f;

        private Collider2D col;
        private Color baseColor;

        private void Awake()
        {
            SetInitialStats();
            spriteRenderer = GetComponent<SpriteRenderer>();
            col = GetComponent<Collider2D>();
            baseColor = spriteRenderer.color;

            sm = new EnemyStateMachine<State>();
            sm.Define(State.Vulnerable,
                enter: EnterVulnerable,
                tick: TickVulnerable,
                fixedTick: DriftTowardsPlayer);
            sm.Define(State.Evasive,
                enter: EnterEvasive,
                tick: TickEvasive,
                fixedTick: DriftTowardsPlayer);
            sm.Start(State.Vulnerable);
        }

        private void Update()
        {
            sm.Tick();
        }

        private new void FixedUpdate()
        {
            sm.FixedTick();
        }

        private void DriftTowardsPlayer()
        {
            if (DistanceToTarget(playerPosition) < followStopDistance)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }
            Vector2 toPlayer = (playerPosition - transform.position).normalized;
            Vector2 perpendicular = new Vector2(-toPlayer.y, toPlayer.x);
            float wobble = Mathf.Sin(Time.time * wobbleFrequency) * wobbleAmplitude;

            Vector2 direction = (toPlayer + perpendicular * wobble).normalized;
            rb.linearVelocity = direction * _normalMoveSpeed;
        }

        private void EnterVulnerable()
        {
            sm.StateTimer.StartTimer(vulnerableDuration);
            col.enabled = true;
            spriteRenderer.color = baseColor;
        }

        private void TickVulnerable()
        {
            if (sm.StateTimer.Done)
                sm.ChangeState(State.Evasive);
        }

        private void EnterEvasive()
        {
            sm.StateTimer.StartTimer(evasiveDuration);
            col.enabled = false;
        }

        private void TickEvasive()
        {
            float flicker = Mathf.Lerp(evasiveMinAlpha, evasiveMaxAlpha, (Mathf.Sin(Time.time * flickerSpeed) + 1f) * 0.5f);
            spriteRenderer.color = new Color(baseColor.r, baseColor.g, baseColor.b, flicker);

            if (sm.StateTimer.Done)
                sm.ChangeState(State.Vulnerable);
        }
    }
}