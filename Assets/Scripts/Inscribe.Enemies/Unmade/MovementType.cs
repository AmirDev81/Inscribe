using Inscribe.Player;
using UnityEngine;
namespace Inscribe.Enemies.Unmade
{
    public class MovementPhase1 : MovementType
    {
        int index = 1;
        protected override void PickNextTarget()
        {
            offset = new Vector3(offset.x * -index, offset.y * index);
            Target = offset + PlayerScript.Instance.transform.position;
            index *= -1;
        }
    }
    public class MovementPhase2 : MovementType
    {
        int index = -1;

        protected override void PickNextTarget()
        {
            offset = new Vector3(offset.x * index, offset.y * -1);
            Target = offset + PlayerScript.Instance.transform.position;
            index *= -1;
        }
    }

    public abstract class MovementType
    {
        protected Vector3 offset = new Vector3(7, 7);
        protected Vector3 Target;
        protected float MoveSpeed;

        public virtual void TickMovement(Transform boss)
        {
            var dir = Target - boss.position;
            boss.GetComponent<Rigidbody2D>().linearVelocity = dir.normalized * MoveSpeed;
            if (Vector3.Distance(boss.position, Target) < 1)
            {
                boss.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                PickNextTarget();
            }
        }
        
        public virtual void StartMovement(Transform boss,float moveSpeed)
        {
            TickMovement(boss);
            MoveSpeed = moveSpeed;
        }

        public virtual void StopMovement() => MoveSpeed = 0;


        protected abstract void PickNextTarget();
    }

    public class PassiveMovement
    {
        MovementType currentType;
        Transform Boss;

        public PassiveMovement(Transform boss) => Boss = boss;

        public void SetMovementType(UnmadePhaseType type)
        {
            currentType = type switch
            {
                UnmadePhaseType.Phase1 => new MovementPhase1(),
                UnmadePhaseType.FakePhase2 => new MovementPhase2(),
                _ => null,
            };
        }

        public void StartMovement(float moveSpeed) => currentType?.StartMovement(Boss, moveSpeed);
        public void TickMovement() => currentType?.TickMovement(Boss);
        public void StopMovement() => currentType?.StopMovement();    
    }
}