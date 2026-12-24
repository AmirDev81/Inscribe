using System.Collections.Generic;

namespace Inscribe.ComboLogic
{
    public class ComboManager
    {
        public IReadOnlyList<Combo> Combos => allcombos;
        private readonly List<Combo> allcombos = new List<Combo>();
        private readonly int MAXCOUNT = 6;
        private IReadOnlyList<IComboSlot> slots;
        public ComboManager(IReadOnlyList<IComboSlot> slots)
        {
            this.slots = slots;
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
            }
            else
            {
                allcombos[match].IncreaseFragments();
            }
            CheckCombos();
        }

        public void CheckCombos()
        {
            foreach (Combo combo in allcombos)
            {
                if (combo.CompletedFragments)
                    RecipeJournal.Discover(combo.Recipe.comboType);


                if (IsComboExists(combo))
                {
                    if (combo.CompletedFragments)
                    {
                        if (!combo.isActive)
                        {
                            combo.Equip();
                            RecipeJournal.Discover(combo.Recipe.comboType);
                        }
                    }
                    else
                    {
                        combo.State = ComboState.NotActive;
                    }
                }
                else
                {
                    SetSlot(combo.lowerSlotInRing, false);
                    combo.Unequip();
                }
            }
        }

        public bool IsComboExists(Combo combo)
        {
            int index = -1;
            var shape1 = combo.Recipe.shape1;
            var shape2 = combo.Recipe.shape2;
            bool flag = false;

            for (int i = 0; i < MAXCOUNT; i++)
            {
                if (slots[i].shape?.type == shape1)
                {
                    index = i;
                    var l = (index - 1 + MAXCOUNT) % MAXCOUNT;
                    var u = (index + 1) % MAXCOUNT;

                    if (slots[l].shape?.type == shape2 || slots[u].shape?.type == shape2)
                    {
                        combo.State = ComboState.NotActive;
                        combo.lowerSlotInRing = slots[l].shape?.type == shape2 ? slots[l].Index : slots[i].Index;
                        SetSlot(combo.lowerSlotInRing, true);
                        flag = true;
                    }
                    else
                    {
                        continue;
                    }
                }
            }
            return flag;
        }
    }
}