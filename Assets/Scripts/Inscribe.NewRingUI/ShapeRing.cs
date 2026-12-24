using Inscribe.Core;
using Inscribe.Shapes;
using Inscribe.ComboLogic;
using System;
namespace Inscribe.NewRingUI
{
    public class ShapeRing : Singleton<ShapeRing>
    {
        public const int SlotCount = 6;

        // Index 0 is the Front slot, then clockwise.
        private readonly ShapeData[] slots = new ShapeData[SlotCount];
        private ComboManager comboManager;

        public event Action Changed;

        public int InstalledCount { get; private set; }
        private void Awake()
        {
            comboManager = new ComboManager(slots);
        }

        public ShapeData Get(int slot)
        {
            return slots[slot];
        }

        // A shape already in the target slot is replaced and lost.
        public void InstallFromReserve(ShapeReserve reserve, int reserveIndex, int slot)
        {
            ShapeData shape = reserve.Shapes[reserveIndex];

            if (slots[slot] == null)
            {
                InstalledCount++;
            }
            else
            {
                var oldShape = slots[slot];
                reserve.Add(oldShape);
                oldShape.shape.Unequip();
            }
            slots[slot] = shape;
            shape.shape.Equip();
            shape.shape.CheckBounes(slot == 0);
            comboManager.CheckCombos();
            reserve.RemoveAt(reserveIndex);
            Changed?.Invoke();
        }
    }
}
