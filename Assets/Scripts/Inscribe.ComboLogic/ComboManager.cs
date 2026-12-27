using Inscribe.Shapes;
using System.Collections.Generic;
using Inscribe.Core;

namespace Inscribe.ComboLogic
{
    public readonly struct ComboMatch
    {
        public int FirstSlot { get; }
        public int SecondSlot { get; }
        public bool IsFront { get; }

        public ComboMatch(int firstSlot, int secondSlot, int frontSlotIndex)
        {
            FirstSlot = firstSlot;
            SecondSlot = secondSlot;

            IsFront =
                FirstSlot == frontSlotIndex ||
                SecondSlot == frontSlotIndex;
        }
    }

    public class ComboManager
    {
        public IReadOnlyList<Combo> Combos => allcombos;

        private readonly List<Combo> allcombos = new List<Combo>();

        private readonly Dictionary<Combo, List<ComboMatch>> matchesByCombo =
            new Dictionary<Combo, List<ComboMatch>>();

        private const int MAXCOUNT = 6;
        private readonly IReadOnlyList<IComboSlot> slots;

        public ComboManager(IReadOnlyList<IComboSlot> slots)
        {
            this.slots = slots;
        }
        private int frontSlotIndex;

        public void SetFrontSlotIndex(int index)
        {
            frontSlotIndex = index;
        }
        public IReadOnlyList<ComboMatch> GetMatches(Combo combo)
        {
            if (matchesByCombo.TryGetValue(combo, out var matches))
                return matches;

            return System.Array.Empty<ComboMatch>();
        }

        public void SetSlot(int index, bool toggle)
        {
            if (index != -1)
                slots[index].setQuestionMark(toggle);
        }

        public void AddCombo(Combo combo)
        {
            int match = allcombos.FindIndex(t => t.Recipe == combo.Recipe);

            if (match == -1)
            {
                combo.State = ComboState.Null;
                allcombos.Add(combo);
                matchesByCombo.Add(combo, new List<ComboMatch>());
            }

            CheckCombos();
        }

        public void CheckCombos()
        {
            foreach (Combo combo in allcombos)
            {
                bool exists = IsComboExists(combo);

                if (!exists)
                {
                    if (combo.isActive)
                        combo.Unequip();
                    else
                        combo.State = ComboState.Null;

                    continue;
                }

                CombosActive.Discover(combo.Recipe.comboType);

                if (CombosActive.IsUnlocked(combo.Recipe.comboType))
                {
                    if (!combo.isActive)
                        combo.Equip();
                }
                else
                {
                    if (combo.isActive)
                        combo.Unequip();
                    else
                        combo.State = ComboState.NotActive;
                }
            }
        }
        public bool IsComboExists(Combo combo)
        {
            List<ComboMatch> matches = matchesByCombo[combo];
            matches.Clear();

            int previousMarker = combo.lowerSlotInRing;
            combo.lowerSlotInRing = -1;

            ShapeTypes shape1 = combo.Recipe.shape1;
            ShapeTypes shape2 = combo.Recipe.shape2;

            for (int i = 0; i < MAXCOUNT; i++)
            {
                int next = (i + 1) % MAXCOUNT;

                ShapeTypes? firstType = slots[i].shape?.type;
                ShapeTypes? secondType = slots[next].shape?.type;

                bool isMatch =
                    (firstType == shape1 && secondType == shape2) ||
                    (firstType == shape2 && secondType == shape1);

                if (!isMatch)
                    continue;

                matches.Add(new ComboMatch(i, next, frontSlotIndex));
            }

            if (matches.Count == 0)
            {
                SetSlot(previousMarker, false);
                return false;
            }

            combo.lowerSlotInRing = matches[0].FirstSlot;

            if (previousMarker != combo.lowerSlotInRing)
                SetSlot(previousMarker, false);

            SetSlot(combo.lowerSlotInRing, true);

            combo.State = ComboState.NotActive;
            return true;
        }
        public bool TryUnlockCombo(ComboType type)
        {
            Combo combo = allcombos.Find(c => c.Recipe.comboType == type);

            if (combo == null || CombosActive.IsUnlocked(type))
                return false;

            if (!IsComboExists(combo))
                return false;

            PlayerStats stats = PlayerStats.Instance;

            if (stats == null || !stats.TrySpendActivationRune())
                return false;

            if (!CombosActive.TryUnlock(type))
            {
                stats.AddActivationRunes(1);
                return false;
            }

            CheckCombos();
            return true;
        }
    }

}