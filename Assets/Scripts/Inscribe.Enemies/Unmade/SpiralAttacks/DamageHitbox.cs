using UnityEngine;

namespace Inscribe.Enemies.Unmade.SpiralAttacks
{
    [RequireComponent(typeof(Collider2D))]
    public class DamageHitbox : MonoBehaviour
    {
        [SerializeField] private ContactDamageDealer Dealer;
        private void OnTriggerStay2D(Collider2D other) => Dealer?.TryHit(other);
    }
}