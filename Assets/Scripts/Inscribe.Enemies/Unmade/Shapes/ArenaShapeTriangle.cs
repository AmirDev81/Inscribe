using Inscribe.Player;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.Shapes
{

    public class ArenaShapeTriangle : ArenaShape
    {
        private bool isPlayerInsideTriangle;
        public override void ApplyEffect(PlayerScript player)
        {
            if (isPlayerInsideTriangle)
                PlayerMovementModifier.AddInversion();
        }

        public override void RemoveEffect(PlayerScript player)
            => PlayerMovementModifier.RemoveInversion();

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            isPlayerInsideTriangle = true;
            Invoke("DelayedDeactivation", 1);
        }
        protected override void OnTriggerStay2D(Collider2D other)
        {
            base.OnTriggerStay2D(other);
            if (!other.CompareTag("Player")) return;
            isPlayerInsideTriangle = true;
            Invoke("DelayedDeactivation", 1);
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            isPlayerInsideTriangle = false;
            Invoke("DelayedDeactivation", 1);
        }

        private void DelayedDeactivation()
        {
            Deactivate();
        }
        private void DelayedActivation()
        {
            Activate();
        }
    }
}