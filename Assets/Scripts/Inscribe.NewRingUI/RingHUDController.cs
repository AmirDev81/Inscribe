using UnityEngine;
using UnityEngine.UI;

namespace Inscribe.NewRingUI
{
    public class RingHUDController : MonoBehaviour
    {
        [Header("Slot References")]
        [SerializeField]
        private Image[] slotFrames =
            new Image[ShapeRing.SlotCount];

        [SerializeField]
        private RawImage[] slotIcons =
            new RawImage[ShapeRing.SlotCount];

        [Header("Slot Colors")]
        [SerializeField]
        private Color emptyColor =
            new Color(0.08f, 0.08f, 0.08f, 0.65f);

        [SerializeField]
        private Color occupiedColor =
            new Color(0.15f, 0.15f, 0.15f, 0.85f);

        [SerializeField]
        private Color frontColor =
            new Color(0f, 0.85f, 1f, 1f);

        private ShapeRing ring;

        private void OnEnable()
        {
            ring = ShapeRing.Instance;

            if (ring == null)
            {
                Debug.LogError(
                    "[RingHUDController] ShapeRing instance not found.",
                    this
                );
                return;
            }

            ring.Changed += RefreshHUD;
            RefreshHUD();
        }

        private void OnDisable()
        {
            if (ring != null)
                ring.Changed -= RefreshHUD;
        }

        private void RefreshHUD()
        {
            for (int i = 0; i < ShapeRing.SlotCount; i++)
            {
                ShapeData shape = ring.Get(i);
                bool isFront = i == ring.FrontSlotIndex;

                slotIcons[i].texture =
                    shape != null ? shape.Icon : null;

                slotIcons[i].color =
                    shape != null ? shape.Color : Color.white;

                slotIcons[i].enabled =
                    shape != null && shape.Icon != null;

                slotFrames[i].color = isFront
                    ? frontColor
                    : shape != null
                        ? occupiedColor
                        : emptyColor;
            }
        }
    }
}
