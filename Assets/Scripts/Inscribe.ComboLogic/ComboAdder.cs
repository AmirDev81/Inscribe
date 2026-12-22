using Inscribe.Core;
using System.Collections.Generic;

namespace Inscribe.ComboLogic
{
    public class ComboAdder
    {
        ComboManager comboManager;
        List<ComboRecipe> comboRecipes;
        PlayerStats stats;
        public ComboAdder(ComboManager comboManager, List<ComboRecipe> comboRecipes, PlayerStats stats)
        {
            this.comboManager = comboManager;
            this.comboRecipes = comboRecipes;
            this.stats = stats;
        }

        public void AddAllCombos()
        {
            foreach (var recipe in comboRecipes)
            {
                var combo = new Combo(recipe, stats);
                if (RecipeJournal.IsDiscovered(recipe.comboType))
                    combo.numberOfFragments = recipe.Fragments;

                comboManager.AddCombo(combo);
            }
        }
    }
}
