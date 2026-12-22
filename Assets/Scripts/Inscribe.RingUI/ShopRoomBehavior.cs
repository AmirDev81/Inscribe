using Inscribe.ComboLogic;
using Inscribe.Core;
using Inscribe.Map;
using Inscribe.Shapes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.RingUI
{
    [CreateAssetMenu(menuName = "Inscribe/Shop Room Behavior")]
    public class ShopRoomBehavior : RoomBehavior
    {
        [System.Serializable]
        public class FragmentStock
        {
            public ComboRecipe recipe;
            public int unlockStep;
            public int price;
        }

        public ShapeDropTable dropTable;
        public List<FragmentStock> possibleFragments;
        public int stockSize = 4;

        private readonly List<ShapeEntry> currentShapeStock = new();
        private readonly List<FragmentStock> currentFragmentStock = new();

        public override void OnEnter(Room room)
        {
            if (currentShapeStock.Count > 0 || currentFragmentStock.Count > 0) return;

            var availableShapes = dropTable.entries.FindAll(s => dropTable != null && dropTable.IsUnlocked(s.shapeType));
            var availableFragments = possibleFragments.FindAll(f => MetaProgress.IsUnlocked(f.unlockStep));

            for (int i = 0; i < stockSize; i++)
            {
                bool pickFragment = availableFragments.Count > 0 && Random.value < 0.4f;

                if (pickFragment)
                {
                    var pick = availableFragments[Random.Range(0, availableFragments.Count)];
                    currentFragmentStock.Add(pick);
                    availableFragments.Remove(pick);
                }
                else if (availableShapes.Count > 0)
                {
                    var pick = availableShapes[Random.Range(0, availableShapes.Count)];
                    currentShapeStock.Add(pick);
                    availableShapes.Remove(pick);
                }
            }

            ShopUIManager.Instance?.ShowStock(currentShapeStock, currentFragmentStock, this);
        }

        public override void OnExit(Room room)
        {
            ShopUIManager.Instance?.HideStock();
            ShopUIManager.Instance?.HideButton(false);
        }

        public bool TryBuyShape(ShapeEntry stock)
        {
            if (!PlayerStats.Instance.TrySpendShards(stock.price)) return false;

            var item = ShapeFactory.Create(stock.shapeType, stock.icon, stock.shapeStats, PlayerStats.Instance);
            Inventory.Instance.Add(item);

            currentShapeStock.Remove(stock);
            ShopUIManager.Instance?.RefreshStock(currentShapeStock, currentFragmentStock);
            return true;
        }

        public bool TryBuyFragment(FragmentStock stock)
        {
            if (!PlayerStats.Instance.TrySpendShards(stock.price)) return false;

            var combo = new Combo(stock.recipe, PlayerStats.Instance);
            Inventory.Instance.AddCombo(combo);

            currentFragmentStock.Remove(stock);
            ShopUIManager.Instance?.RefreshStock(currentShapeStock, currentFragmentStock);
            return true;
        }
    }
}