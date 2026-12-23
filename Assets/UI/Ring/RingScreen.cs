using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class RingScreen : MonoBehaviour
{
    private VisualElement root;
    private Button closeButton;

    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("root");
        closeButton = root.Q<Button>("closeButton");
        closeButton.clicked += Hide;
    }

    private void OnDisable()
    {
        closeButton.clicked -= Hide;
    }

    public void Show()
    {
        root.style.display = DisplayStyle.Flex;
    }

    public void Hide()
    {
        root.style.display = DisplayStyle.None;
    }
}
