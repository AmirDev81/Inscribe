using UnityEngine;

namespace Inscribe.Core
{
    public class ActivationRunePickup : PickUp
    {
        protected override void PickUpAction()
        {
            var stats = PlayerStats.Instance;

            if (stats == null)
            {
                Debug.LogWarning("[ActivationRunePickup] PlayerStats instance not found.",this);
                return;
            }

            stats.AddActivationRunes(1);
            Destroy(gameObject);
        }
    }
}
