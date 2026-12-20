using UnityEngine;
using UnityEngine.EventSystems;

namespace Inscribe.RingUI
{
    public class StoredShapes : Slot, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        private void Awake()
        {
            image.enabled = false;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (shape == null) return;

            if (Inventory.Instance.Center.shape != null)
            {
                Inventory.Instance.DumpLeftover();
            }

            Inventory.Instance.Add(shape);
            SetShape(null);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (shape == null) return;
            image.gameObject.transform.position = new Vector3(image.gameObject.transform.position.x - 3, transform.position.y);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (shape == null) return;
            image.gameObject.transform.position = new Vector3(image.gameObject.transform.position.x + 3, transform.position.y);
        }

        public override void SetShapeIcon(Sprite sprite)
        {
            image.gameObject.transform.position = new Vector3(transform.position.x, transform.position.y);
            image.enabled = sprite == null ? false : true;
            image.sprite = sprite;
        }
    }
}