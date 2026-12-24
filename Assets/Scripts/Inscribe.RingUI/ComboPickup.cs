using Inscribe.ComboLogic;
using Inscribe.Core;
namespace Inscribe.RingUI
{
    public class ComboPickup : PickUp
    {
        public ComboRecipe Recipe;
        protected override void PickUpAction()
        {
            var combo = new Combo(Recipe, PlayerStats.Instance);
            Inventory.Instance.AddCombo(combo);
            Destroy(gameObject);
        }
    }
}
