using Inscribe.Shapes;
using System.Collections.Generic;

namespace Inscribe.RingUI
{
    public class SlotsManager
    {
        private List<RingSlot> slots;
        private List<StoredShapes> storedShapes;
        private readonly int MAXSTORED;
        private Slot center;

        public SlotsManager(List<RingSlot> slots, List<StoredShapes> storedShapes, int mAXSTORED, Slot center)
        {
            this.slots = slots;
            this.storedShapes = storedShapes;
            MAXSTORED = mAXSTORED;
            this.center = center;
        }

        public bool AddToSlot(int slotIndex)
        {
            if (center.shape == null)
                return false;

            var temp = center.shape;

            if (slots[slotIndex].shape != null)
            {
                var previous = slots[slotIndex].shape;
                previous.Unequip();
                if (!DumpLeftover(slots[slotIndex]))
                {
                    // No room in storage: keep the old shape equipped instead of losing it.
                    previous.Equip();
                    return false;
                }
            }

            slots[slotIndex].SetShape(temp);
            slots[slotIndex].shape.Equip();
            center.SetShape(null);
            return true;
        }

        /// <summary>Moves the shape in <paramref name="slot"/> to storage. Returns false when storage is full.</summary>
        public bool DumpLeftover(Slot slot)
        {
            if (slot.shape == null) return true;

            for (int i = 0; i < MAXSTORED; i++)
            {
                if (storedShapes[i].shape != null) continue;

                storedShapes[i].SetShape(slot.shape);
                slot.SetShape(null);
                return true;
            }

            return false;
        }
    }
}
