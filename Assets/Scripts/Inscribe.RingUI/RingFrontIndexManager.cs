using Inscribe.Shapes;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.RingUI
{
    public class RingFrontIndexManager
    {
        private int activeSlotIndex;
        private readonly int MAXCOUNT;
        private List<RingSlot> slots;
        public RingFrontIndexManager(int maxCount, List<RingSlot> slots)
        {
            MAXCOUNT = maxCount;
            this.slots = slots;
        }
        public void Awake()
        {
            activeSlotIndex = 1;
            ActivateSlot(1);
        }
        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                activeSlotIndex = (activeSlotIndex + 1) % MAXCOUNT;
                ActivateSlot(activeSlotIndex);
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                activeSlotIndex = (activeSlotIndex - 1 + MAXCOUNT) % MAXCOUNT;
                ActivateSlot(activeSlotIndex);
            }
        }
        private void ActivateSlot(int index)
        {
            foreach (var slot in slots)
                slot.ToggleMainSlot(false);

            slots[index].ToggleMainSlot(true);
        }


        public ShapeTypes FrontShape()
        {
            if (slots[activeSlotIndex].shape != null)
                return slots[activeSlotIndex].shape.type;
            return ShapeTypes.Null;
        }
    }
}