using Inscribe.Player;
using UnityEngine;
namespace Inscribe.Enemies
{
    public class EnemyStar : Enemy
    {
        enum State { Chasing, WindUp, Cooldown }
        private EnemyStateMachine<State> sm;

        [Header("Star")]
        public float triggerRange = 3f;
        public float blastRadius = 2f;
        public float blastDamage = 10f;
        public float windUpDuration = 1f;
        public float cooldownDuration = 2f;

        [Header("Visuals")]
        public Transform blastIndicator;
        private Vector3 bodyBaseScale;

        private void Awake()
        {
            SetInitialStats();
            spriteRenderer = GetComponent<SpriteRenderer>();
            bodyBaseScale = transform.localScale;

            if (blastIndicator != null)
            {
                blastIndicator.localScale = Vector3.zero;
                blastIndicator.gameObject.SetActive(false);
            }

            sm = new EnemyStateMachine<State>();
            sm.Define(State.Chasing,
                tick: TickChasing,
                fixedTick: () => MoveTowards(playerPosition, _normalMoveSpeed));
            sm.Define(State.WindUp,
                enter: EnterWindUp,
                tick: TickWindUp,
                fixedTick: () => rb.linearVelocity = Vector2.zero);
            sm.Define(State.Cooldown,
                enter: EnterCooldown,
                tick: TickCooldown,
                fixedTick: () => rb.linearVelocity = Vector2.zero);
            sm.Start(State.Chasing);
        }

        private void Update()
        {
            sm.Tick();
        }

        private new void FixedUpdate()
        {
            sm.FixedTick();
        }

        private void TickChasing()
        {
            if (DistanceToTarget(playerPosition) <= triggerRange)
                sm.ChangeState(State.WindUp);
        }

        private void EnterWindUp()
        {
            sm.StateTimer.StartTimer(windUpDuration);

            if (blastIndicator != null)
                blastIndicator.gameObject.SetActive(true);
        }

        private void TickWindUp()
        {
            float t = sm.StateTimer.Value01;

            transform.localScale = bodyBaseScale * (1f + 0.3f * t);

            if (blastIndicator != null)
                blastIndicator.localScale = new Vector3(1 / bodyBaseScale.x, 1 / bodyBaseScale.y, 1 / bodyBaseScale.z) * (blastRadius * 2f) * t;

            if (sm.StateTimer.Done)
                Detonate();
        }

        private void Detonate()
        {
            transform.localScale = bodyBaseScale;

            if (blastIndicator != null)
            {
                blastIndicator.gameObject.SetActive(false);
                blastIndicator.localScale = Vector3.zero;
            }

            if (DistanceToTarget(playerPosition) <= blastRadius)
            {
                PlayerScript.Instance.TakeDamage(blastDamage);
            }

            sm.ChangeState(State.Cooldown);
        }

        private void EnterCooldown()
        {
            sm.StateTimer.StartTimer(cooldownDuration);
        }

        private void TickCooldown()
        {
            if (sm.StateTimer.Done)
                sm.ChangeState(State.Chasing);
        }
    }
}