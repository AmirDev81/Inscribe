using UnityEngine;
using UnityEngine.UIElements;
using Inscribe.Shapes;
namespace Inscribe.NewRingUI
{
    [RequireComponent(typeof(UIDocument))]
    public class RingScreen : MonoBehaviour
    {
        private ShapeReserve reserve;

        private VisualElement root;
        private VisualElement reserveList;
        private Label reserveCounter;
        private Button closeButton;

        private void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("root");
            reserveList = root.Q<VisualElement>("reserveList");
            reserveCounter = root.Q<Label>("reserveCounter");
            closeButton = root.Q<Button>("closeButton");

            closeButton.clicked += Hide;
            reserve = ShapeReserve.Instance;
            reserve.Changed += RefreshReserve;
            RefreshReserve();
        }

        private void OnDisable()
        {
            closeButton.clicked -= Hide;
            reserve.Changed -= RefreshReserve;
        }

        public void Show()
        {
            root.style.display = DisplayStyle.Flex;
        }

        public void Hide()
        {
            root.style.display = DisplayStyle.None;
        }

        private void RefreshReserve()
        {
            reserveList.Clear();

            // Newest first.
            for (int i = reserve.Shapes.Count - 1; i >= 0; i--)
            {
                reserveList.Add(CreateReserveSlot(reserve.Shapes[i], i == reserve.NewIndex));
            }

            reserveCounter.text = $"{reserve.Shapes.Count:00} / {ShapeReserve.Capacity:00}";
        }

        private VisualElement CreateReserveSlot(ShapeData shape, bool isNew)
        {
            VisualElement slot = new VisualElement();
            slot.AddToClassList("reserve-slot");

            VisualElement icon = new VisualElement();
            icon.AddToClassList("slot-icon");
            if(shape.Icon != null)
            {
                icon.style.backgroundImage = new StyleBackground(shape.Icon);
                icon.style.unityBackgroundImageTintColor = shape.Color;
            }
            slot.Add(icon);

            VisualElement info = new VisualElement();
            info.Add(CreateLabel(shape.DisplayName, "slot-name"));

            foreach (string line in shape.StatLines)
            {
                info.Add(CreateLabel(line, "slot-stat"));
            }

            slot.Add(info);

            if (isNew)
            {
                slot.AddToClassList("new-shape");
                slot.Add(CreateLabel("NEW", "new-tag"));
            }

            return slot;
        }

        private Label CreateLabel(string text, string className)
        {
            Label label = new Label(text);
            label.AddToClassList(className);
            return label;
        }
    }
}
