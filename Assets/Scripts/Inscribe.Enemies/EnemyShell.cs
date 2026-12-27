using Inscribe.Enemies;
using UnityEngine;

public class EnemyShell : Enemy
{
    enum State { Open, Close }
    private EnemyStateMachine<State> sm;

    [SerializeField] private float openDuration;
    [SerializeField] private float closeDuration;
    [SerializeField] private Animator anim;

    private void Awake()
    {
        SetInitialStats();
        spriteRenderer = GetComponent<SpriteRenderer>();

        sm = new EnemyStateMachine<State>();
        sm.Define(State.Open,
            enter: () => { 
                sm.StateTimer.StartTimer(openDuration); 
                anim?.SetBool("open", true); 
            },
            tick: () => { 
                if (sm.StateTimer.Done) 
                    sm.ChangeState(State.Close); 
            });
        sm.Define(State.Close,
            enter: () => { 
                sm.StateTimer.StartTimer(closeDuration); 
                
                anim?.SetBool("open", false); 
            },
            tick: () => { if (sm.StateTimer.Done) 
                    sm.ChangeState(State.Open); 
            });
        sm.Start(State.Close);
    }
    private void Update()
    {
        MoveTowards(playerPosition, DistanceToTarget(playerPosition) > followStopDistance ? _normalMoveSpeed : 0);
        sm.Tick();
    }
    public override void TakeDamage(float damage)
    {
        base.TakeDamage(sm.CurrentState == State.Close ? (damage * 0.45f) : damage);
    }
}