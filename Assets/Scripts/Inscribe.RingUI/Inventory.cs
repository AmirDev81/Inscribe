using Inscribe.Core;
using Inscribe.Shapes;
using System.Collections.Generic;
using UnityEngine;
using Inscribe.ComboLogic;
namespace Inscribe.RingUI
{
    public class Inventory : Singleton<Inventory>
    {
        public Slot Center;

        [SerializeField] private List<RingSlot> slots = new List<RingSlot>();
        [SerializeField] private List<StoredShapes> storedShapes = new List<StoredShapes>();

        [SerializeField] private List<ComboRecipe> comboRecipes = new List<ComboRecipe>();

        private RingFrontIndexManager _frontIndexManager;
        private SlotsManager _slotsManager;
        private ComboManager _comboManager;
        private ComboAdder _comboAdder;

        public const int MAXCOUNT = 6;
        public const int MAXSTORED = 6;

        private void Start()
        {
            _comboManager = new ComboManager(slots);
            _frontIndexManager = new RingFrontIndexManager(MAXCOUNT, slots);
            _slotsManager = new SlotsManager(slots, storedShapes, MAXSTORED, Center);
            _comboAdder = new ComboAdder(_comboManager, comboRecipes, PlayerStats.Instance);
            _comboAdder.AddAllCombos();
            _frontIndexManager.Awake();
        }

        private void Update()
        {
            _frontIndexManager.Update();
        }
        public void Add(Shape shape)
        {
            if (Center.shape != null && !DumpLeftover())
                Debug.LogWarning("[Inventory] Shape storage is full; replacing the shape in the center slot.");

            Center.SetShape(shape);
        }

        public bool DumpLeftover() => _slotsManager.DumpLeftover(Center);

        public bool AddToSlot(int slotIndex)
        {
            if (!_slotsManager.AddToSlot(slotIndex)) return false;

            _comboManager.CheckCombos();
            return true;
        }
        public void AddCombo(Combo combo)
        {
            _comboManager.AddCombo(combo);
        }


    }
}
