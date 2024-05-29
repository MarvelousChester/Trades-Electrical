using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ToastMessageUI : MonoBehaviour
{
    [field: SerializeField]
    public UnityEvent<VisualElement> ToastInitialized { get; private set; } = new();
    [field: SerializeField] public UnityEvent ToastOpened { get; private set; } = new();
    [field: SerializeField] public UnityEvent ToastClosed { get; private set; } = new();

    private VisualElement rootElement;
    private Label msgLabel;
    private VisualElement icon;

    private void Start()
    {
        rootElement = GetComponent<UIDocument>().rootVisualElement;
        ToastInitialized?.Invoke(rootElement);
        msgLabel = rootElement.Q<Label>("Message");
        icon = rootElement.Q<VisualElement>("Icon");
        Display(false);
    }

    public void Display(bool display)
    {
        if (display)
        {
            rootElement.style.display = DisplayStyle.Flex;
            ToastOpened?.Invoke();
        }
        else
        {
            rootElement.style.display = DisplayStyle.None;
            ToastClosed?.Invoke();
        }
    }

    public void SetMessage(string message)
    {
        msgLabel.text = message;
    }

    public void SetIcon(Sprite image)
    {
        icon.style.backgroundImage = new StyleBackground(image);
    }
}
