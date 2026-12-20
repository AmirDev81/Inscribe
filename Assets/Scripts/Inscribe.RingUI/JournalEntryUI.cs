using Inscribe.ComboLogic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Inscribe.RingUI
{
    public class JournalEntryUI : MonoBehaviour
    {
        public Image shapeIconA;
        public Image shapeIconB;
        public TMP_Text comboNameLabel;
        public TMP_Text descriptionLabel;
        public GameObject lockedOverlay;
        public CanvasGroup canvasGroup;

        public void SetDiscovered(ComboRecipe recipe, Sprite iconA, Sprite iconB)
        {
            shapeIconA.sprite = iconA;
            shapeIconB.sprite = iconB;
            comboNameLabel.SetText(recipe.comboName);
            descriptionLabel.SetText(recipe.description);

            lockedOverlay.SetActive(false);
            canvasGroup.alpha = 1f;
        }

        public void SetUndiscovered()
        {
            shapeIconA.sprite = null;
            shapeIconB.sprite = null;
            comboNameLabel.SetText("???");
            descriptionLabel.SetText("Discover all fragments to unlock");

            lockedOverlay.SetActive(true);
            canvasGroup.alpha = 0.5f;
        }
    }
}