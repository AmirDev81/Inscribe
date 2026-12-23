using Inscribe.Core;
using Inscribe.Shapes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Inscribe.RingUI
{
    public class ShopSlotUI : MonoBehaviour
    {
        public Image icon;
        public TMP_Text nameLabel;
        public TMP_Text priceLabel;
        public Button buyButton;
        public CanvasGroup canvasGroup;

        private ShapeEntry shapeStock;
        private ShopRoomBehavior.FragmentStock fragmentStock;
        private ShopRoomBehavior owner;

        private void Awake()
        {
            buyButton.onClick.AddListener(OnBuyClicked);
        }

        public void SetShape(ShapeEntry stock, ShopRoomBehavior owner)
        {
            shapeStock = stock;
            fragmentStock = null;
            this.owner = owner;

            //icon.sprite = stock.icon;
            nameLabel.SetText(stock.shapeType.ToString());
            priceLabel.SetText(stock.price.ToString());

            gameObject.SetActive(true);
            Refresh();
        }

        public void SetFragment(ShopRoomBehavior.FragmentStock stock, ShopRoomBehavior owner)
        {
            fragmentStock = stock;
            shapeStock = null;
            this.owner = owner;

            icon.sprite = null;
            nameLabel.SetText(stock.recipe.comboType.ToString());
            priceLabel.SetText(stock.price.ToString());

            gameObject.SetActive(true);
            Refresh();
        }

        public void Clear()
        {
            shapeStock = null;
            fragmentStock = null;
            gameObject.SetActive(false);
        }

        public void Refresh()
        {
            int price = shapeStock != null ? shapeStock.price : fragmentStock != null ? fragmentStock.price : 0;
            bool affordable = PlayerStats.Instance.Shards >= price;

            buyButton.interactable = affordable;
            canvasGroup.alpha = affordable ? 1f : 0.5f;
        }

        private void OnBuyClicked()
        {
            if (shapeStock != null)
            {
                if (owner.TryBuyShape(shapeStock))
                    Clear();
            }
            else if (fragmentStock != null)
            {
                if (owner.TryBuyFragment(fragmentStock))
                    Clear();
            }
        }
    }
}