using Inscribe.Core;
using Inscribe.Shapes;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Inscribe.RingUI
{
    public class ShopUIManager : Singleton<ShopUIManager>
    {
        public Canvas ShopPanel;
        public TMP_Text ShardsDisplay;
        public List<ShopSlotUI> slots;
        public GameObject ShopButton;

        private ShopRoomBehavior currentOwner;

        private void Awake()
        {
            ShopPanel.enabled = false;
            ShopButton.SetActive(false);
        }

        public void ShowStock(List<ShapeEntry> shapes, List<ShopRoomBehavior.FragmentStock> fragments, ShopRoomBehavior owner)
        {
            currentOwner = owner;
            TogglePanel(true);
            int slotIndex = 0;

            foreach (var shape in shapes)
            {
                if (slotIndex >= slots.Count) break;
                slots[slotIndex].SetShape(shape, owner);
                slotIndex++;
            }

            foreach (var fragment in fragments)
            {
                if (slotIndex >= slots.Count) break;
                slots[slotIndex].SetFragment(fragment, owner);
                slotIndex++;
            }

            for (; slotIndex < slots.Count; slotIndex++)
                slots[slotIndex].Clear();

            UpdateShardsDisplay();
        }

        public void RefreshStock(List<ShapeEntry> shapes, List<ShopRoomBehavior.FragmentStock> fragments)
        {
            foreach (var slot in slots)
                slot.Refresh();

            UpdateShardsDisplay();
        }

        public void HideStock()
        {
            TogglePanel(false);
            currentOwner = null;
        }

        public void TogglePanel(bool toggle)
        {
            ShopPanel.enabled = toggle;
            ShopButton.SetActive(!toggle);
        }
        public void HideButton(bool toggle)
        {
            ShopButton.SetActive(toggle);

        }

        private void UpdateShardsDisplay()
        {
            ShardsDisplay.SetText(PlayerStats.Instance.Shards.ToString());
        }
    }
}