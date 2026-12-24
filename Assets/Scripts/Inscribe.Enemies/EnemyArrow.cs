using Inscribe.Player;
using Inscribe.Utility;
using UnityEngine;
namespace Inscribe.Enemies
{
    public class EnemyArrow : Enemy
    {
        public GameObject shootingLine;
        private LineRenderer shootingLineObj;
        public float shootDistance;

        enum State { Aiming, WindUp, Shooting }
        private EnemyStateMachine<State> sm;

        private Vector3 aimedPosition;
        private Vector3 origin;

        public float aimDuration;
        public float windUpDuration;
        public float shootingDuration;
        public float damage;

        [SerializeField] private float aimOffset;

        private void Awake()
        {
            SetInitialStats();
            spriteRenderer = GetComponent<SpriteRenderer>();
            shootingLineObj = Instantiate(shootingLine, Vector3.zero, Quaternion.identity).GetComponent<LineRenderer>();

            sm = new EnemyStateMachine<State>();
            sm.Define(State.Aiming, enter: () => sm.StateTimer.StartTimer(aimDuration), tick: AimTwordsThePlayer);
            sm.Define(State.WindUp, enter: () => sm.StateTimer.StartTimer(windUpDuration), tick: WindUp);
            sm.Define(State.Shooting, enter: () => sm.StateTimer.StartTimer(shootingDuration), tick: Shoot);
            sm.Start(State.Aiming);
        }

        private void Update()
        {
            sm.Tick();
        }

        private void AimTwordsThePlayer()
        {
            transform.RotateTowardsObject2DLerp(PlayerScript.Instance.transform.position, 0.1f, aimOffset);
            aimedPosition = (PlayerScript.Instance.transform.position - transform.position).normalized * shootDistance;
            origin = transform.position;
            if (sm.StateTimer.Done)
                sm.ChangeState(State.WindUp);
        }

        private void WindUp()
        {
            shootingLineObj.enabled = true;
            shootingLineObj.startColor = new Color(1, 0, 0, 0.5f);
            shootingLineObj.endColor = new Color(1, 0, 0, 0.5f);
            shootingLineObj.SetPosition(0, transform.position);
            shootingLineObj.SetPosition(1, origin + aimedPosition);
            if (sm.StateTimer.Done)
                sm.ChangeState(State.Shooting);
        }

        private void Shoot()
        {
            shootingLineObj.enabled = false;
            transform.position = Vector3.MoveTowards(transform.position, origin + aimedPosition, sm.StateTimer.Value01);
            if (sm.StateTimer.Done)
                sm.ChangeState(State.Aiming);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player") && sm.CurrentState == State.Shooting)
            {
                PlayerScript.Instance.TakeDamage(damage);
            }
        }

        private void OnDestroy()
        {
            Destroy(shootingLineObj.gameObject);
        }
    }
}