using Inscribe.Core;
using Inscribe.Shapes;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.ComboLogic
{
    public enum ComboState
    {
        Active,
        NotActive,
        Null
    }

    public class Combo
    {
        public ComboRecipe Recipe;
        public int numberOfFragments = 0;
        public ComboState State = ComboState.Null;

        public bool CompletedFragments => numberOfFragments >= Recipe.Fragments;

        public int lowerSlotInRing = -1;

        protected readonly List<StatModifier> modifiers = new();

        public bool isActive { get; private set; }

        public Combo(ComboRecipe recipe, PlayerStats stats)
        {
            Recipe = recipe;

            foreach (var s in recipe.statModifiers)
            {
                if (s == null) continue;

                Stat stat = stats != null ? stats.TargetStat(s.statType) : null;
                if (stat == null)
                {
                    Debug.LogWarning($"[Combo] '{recipe.name}' references stat {s.statType}, which has no backing stat.", recipe);
                    continue;
                }

                modifiers.Add(UpgradedStatModifier.GetModifier(stat, s.modifierType, s.amount));
            }
        }

        public bool isSameCombo(ShapeTypes shape1, ShapeTypes shape2)
        {
            return Recipe.shape1 == shape1 && Recipe.shape2 == shape2
            || Recipe.shape2 == shape1 && Recipe.shape1 == shape2;
        }

        public void IncreaseFragments()
        {
            numberOfFragments++;
        }

        public void SetActive(bool active) => CombosActive.SetActive(Recipe.comboType, active);

        public void Equip()
        {
            foreach (StatModifier modifier in modifiers)
            {
                modifier.Apply();
            }
            State = ComboState.Active;
            SetActive(true);
            isActive = true;
        }
        public void Unequip()
        {
            foreach (StatModifier modifier in modifiers)
            {
                modifier.Remove();
            }
            State = ComboState.Null;
            SetActive(false);
            isActive = false;
        }
    }
}
