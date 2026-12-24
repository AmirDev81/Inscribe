using Inscribe.ComboLogic;
using Inscribe.Core;
using Inscribe.Shapes;
using System;
using System.Collections.Generic;
namespace Inscribe.NewRingUI
{
    public class ShapeRing : Singleton<ShapeRing>
    {
        public const int SlotCount = 6;

        private readonly RingSlotState[] slots = new RingSlotState[SlotCount];

        private ComboManager comboManager;
        private bool combosInitialized;

        public event Action Changed;
        public IReadOnlyList<Combo> Combos
        {
            get
            {
                Initialize();
                return comboManager.Combos;
            }
        }
        public IReadOnlyList<ComboMatch> GetMatches(Combo combo)
        {
            Initialize();
            return comboManager.GetMatches(combo);
        }

        public int InstalledCount { get; private set; }
        private bool initialized;
        private void Awake()
        {
            Initialize();
        }

        private void Initialize()
        {
            if (initialized)
                return;
            for (int i = 0; i < SlotCount; i++)
            {
                slots[i] = new RingSlotState(i);
            }

            comboManager = new ComboManager(slots);
            initialized = true;
        }

        public ShapeData Get(int slot)
        {
            if(!initialized)
                Initialize();
            return slots[slot].Data;
        }

        public void InstallFromReserve(ShapeReserve reserve, int reserveIndex, int slot)
        {
            if (slot < 0 || slot >= SlotCount)
                throw new ArgumentOutOfRangeException(nameof(slot));

            ShapeData oldShape = slots[slot].Data;
            ShapeData newShape = reserve.TransferForInstall(reserveIndex, oldShape);

            if (oldShape == null)
                InstalledCount++;
            else
                oldShape.shape.Unequip();

            slots[slot].SetData(newShape);

            newShape.shape.Equip();
            newShape.shape.CheckBounes(slot == 0);

            comboManager.CheckCombos();

            Changed?.Invoke();
        }

        public void InitializeCombos(List<ComboRecipe> recipes)
        {
            Initialize();
            if (combosInitialized)
                return;

            ComboAdder comboAdder = new ComboAdder(
                comboManager,
                recipes,
                PlayerStats.Instance
            );

            comboAdder.AddAllCombos();

            combosInitialized = true;
        }
    }
}
