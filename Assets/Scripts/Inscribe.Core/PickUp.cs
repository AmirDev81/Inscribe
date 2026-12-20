using UnityEngine;

namespace Inscribe.Core
{
    public abstract class PickUp : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                PickUpAction();
            }
        }
        protected abstract void PickUpAction();
    }
}