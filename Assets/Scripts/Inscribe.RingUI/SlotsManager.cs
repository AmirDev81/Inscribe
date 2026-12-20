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
        public void Add(Shape shape)
        {
            DumpLeftover(center);
            center.SetShape(shape);
            PanelManager.Instance.ToggleRingPanel(true);
        }
        public void AddToSlot(int slotIndex)
        {
            if (center.shape == null)
                return;

            var temp = center.shape;

            if (slots[slotIndex].shape != null)
            {
                slots[slotIndex].shape.Unequip();
                DumpLeftover(slots[slotIndex]);
            }

            slots[slotIndex].SetShape(temp);
            slots[slotIndex].shape.Equip();
            center.SetShape(null);
            PanelManager.Instance.ToggleRingPanel(false);
        }

        public void DumpLeftover(Slot slot)
        {

            if (slot.shape != null)
            {
                for (int i = 0; i < MAXSTORED; i++)
                    if (storedShapes[i].shape == null)
                    {
                        storedShapes[i].SetShape(slot.shape);
                        break;
                    }

                slot.SetShape(null);
            }
        }
    }
}