using System.Collections.Generic;

namespace Inscribe.ComboLogic
{
    public class ComboAdder
    {
        ComboManager comboManager;
        List<ComboRecipe> comboRecipes;
        public ComboAdder(ComboManager comboManager, List<ComboRecipe> comboRecipes)
        {
            this.comboManager = comboManager;
            this.comboRecipes = comboRecipes;
        }

        public void AddAllCombos()
        {
            foreach (var recipe in comboRecipes)
            {
                var combo = new Combo(recipe);
                if (RecipeJournal.IsDiscovered(recipe.comboType))
                combo.numberOfFragments = recipe.Fragments;

                comboManager.AddCombo(combo);
            }
        }
    }
}