using Inscribe.ComboLogic;
using Inscribe.Core;
using Inscribe.Shapes;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Inscribe.RingUI
{
    public class JournalUIManager : Singleton<JournalUIManager>
    {
        public Canvas JournalPanel;
        public ShapeDropTable dropTable;
        public List<ComboRecipe> allRecipes;
        public List<JournalEntryUI> entries;

        private ComboCategory? activeFilter;

        private int discoveredCount;
        public TMP_Text discoveredText;

        private void Awake()
        {
            JournalPanel.enabled = false;
        }

        private void OnDestroy()
        {
            PauseController.SetPaused(PauseSource.Journal, false);
        }

        public void OpenJournal()
        {
            JournalPanel.enabled = true;
            PauseController.SetPaused(PauseSource.Journal, true);
            Refresh();
        }

        public void CloseJournal()
        {
            JournalPanel.enabled = false;
            PauseController.SetPaused(PauseSource.Journal, false);
        }

        public void ToggleJournal()
        {
            if (JournalPanel.enabled) CloseJournal();
            else OpenJournal();
        }

        public void SetFilter(int filter)
        {
            activeFilter = filter != -1 ? (ComboCategory)filter : null;
            Refresh();
        }

        public void Refresh()
        {
            discoveredCount = 0;
            var filtered = activeFilter.HasValue
                ? allRecipes.FindAll(r => r.category == (Inscribe.ComboLogic.ComboCategory)activeFilter.Value)
                : allRecipes;

            for (int i = 0; i < entries.Count; i++)
            {
                if (i >= filtered.Count)
                {
                    entries[i].gameObject.SetActive(false);
                    continue;
                }

                var recipe = filtered[i];
                entries[i].gameObject.SetActive(true);

                if (RecipeJournal.IsDiscovered(recipe.comboType))
                {
                    var iconA = dropTable != null ? dropTable.GetIcon(recipe.shape1) : null;
                    var iconB = dropTable != null ? dropTable.GetIcon(recipe.shape2) : null;
                    //entries[i].SetDiscovered(recipe, iconA, iconB);
                    discoveredCount++;

                }
                else
                {
                    entries[i].SetUndiscovered();
                }
            }
            discoveredText.SetText($"Discovered : {discoveredCount}/10");
        }
    }
}