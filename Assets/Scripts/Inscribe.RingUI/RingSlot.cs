using Inscribe.ComboLogic;
using Inscribe.Shapes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Inscribe.RingUI
{
    public class RingSlot : Slot, IComboSlot, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private int index;
        private bool isMainSlot = false;
        private Image RingImage;
        [SerializeField] private Image Pointer;
        [SerializeField] private Image QuestionMark;
        private bool hovered = false;
        public int Index => index;

        public void setQuestionMark(bool toggle)
        {
            QuestionMark.enabled = toggle;
        }

        private void Awake()
        {
            image.enabled = false;
            RingImage = GetComponent<Image>();
            Pointer.enabled = false;
            QuestionMark.enabled = false;
        }

        private void Update()
        {
            RingImage.color = isMainSlot ? Color.yellow : Color.white;
            //RingImage.enabled = shape == null;



            if (hovered && !PanelManager.Instance.RingPanel.enabled)
            {
                HoverExit();
            }
        }

        public void ToggleMainSlot(bool toggle)
        {
            isMainSlot = toggle;
            shape?.CheckBounes(isMainSlot);
        }

        public override void SetShape(Shape item)
        {
            base.SetShape(item);
            shape?.CheckBounes(isMainSlot);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            HoverEnter();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            HoverExit();
        }

        private void HoverEnter()
        {
            hovered = true;
            Pointer.enabled = true;
            var temp = Inventory.Instance.Center.shape;
            if (temp == null) return;

            SetShapeIcon(temp.Icon);

            Inventory.Instance.Center.SetShapeIcon(shape != null ? shape.Icon : null);

        }

        private void HoverExit()
        {
            hovered = false;
            Pointer.enabled = false;
            var temp = Inventory.Instance.Center.shape;
            SetShapeIcon(shape != null ? shape.Icon : null);

            if (temp == null) return;
            Inventory.Instance.Center.SetShapeIcon(temp.Icon);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (Inventory.Instance.AddToSlot(index))
                PanelManager.Instance.ToggleRingPanel(false);
        }


        public void Lerp(Transform at, Vector3 a, Vector3 b, float t)
        {
            at.position = Vector3.Lerp(a, b, t);
        }

    }
}