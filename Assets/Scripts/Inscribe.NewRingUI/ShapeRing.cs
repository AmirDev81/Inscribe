using Inscribe.ComboLogic;
using Inscribe.Core;
using Inscribe.Shapes;
using System;
using System.Collections.Generic;
using UnityEngine;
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
        public bool TryUnlockCombo(ComboType type)
        {
            Initialize();
            return comboManager.TryUnlockCombo(type);
        }
        public int InstalledCount { get; private set; }
        public int FrontSlotIndex { get; private set; } = 0;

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
        private void Update()
        {
            HandleRingRotation();
        }
        public ShapeData Get(int slot)
        {
            if(!initialized)
                Initialize();
            return slots[slot].Data;
        }
        private void HandleRingRotation()
        {
            if (Input.GetKeyDown(KeyCode.Q))
                RotateFront(-1);

            if (Input.GetKeyDown(KeyCode.E))
                RotateFront(1);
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
            newShape.shape.CheckBounes(slot == FrontSlotIndex);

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

        public void RotateFront(int direction)
        {
            if (direction != 1 && direction != -1)
                throw new ArgumentOutOfRangeException(nameof(direction));

            FrontSlotIndex = (FrontSlotIndex + direction + SlotCount) % SlotCount;

            for (int i = 0; i < SlotCount; i++)
            {
                Shape shape = slots[i].shape;

                if (shape != null)
                    shape.CheckBounes(i == FrontSlotIndex);
            }

            comboManager.SetFrontSlotIndex(FrontSlotIndex);
            comboManager.CheckCombos();

            Changed?.Invoke();
        }
    }
}
