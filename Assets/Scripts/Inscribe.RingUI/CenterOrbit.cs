using UnityEngine;

namespace Inscribe.RingUI
{
    public class CenterOrbit : MonoBehaviour
    {
        public GameObject bigRing;
        public GameObject smallRing;
        private Slot slot;

        void Awake() => slot = GetComponent<Slot>();

        void Update()
        {
            bigRing.SetActive(slot.shape == null);
            smallRing.SetActive(slot.shape == null);
            bigRing.transform.Rotate(0, 0, 4 * Time.unscaledDeltaTime);
            smallRing.transform.Rotate(0, 0, -7f * Time.unscaledDeltaTime);
        }
    }
}
