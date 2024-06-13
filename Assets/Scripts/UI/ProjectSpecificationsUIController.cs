using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class ProjectSpecificationsUIController : MonoBehaviour
    {
        private const string CloseButtonName = "BtnClose";

        [field: SerializeField] public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuClosed { get; private set; } = new();
        
        [SerializeField] private Sprite closeButtonBlack;
        [SerializeField] private Sprite closeButtonWhite;
        private VisualElement rootContainer;

        public void DisplayMenu(bool display)
        {
            if(display)
            {
                MenuOpened?.Invoke();
                rootContainer.style.display = DisplayStyle.Flex;
            }
            else
            {
                MenuClosed?.Invoke();
                rootContainer.style.display = DisplayStyle.None;
            }
        }

        private void Start()
        {
            InitUI();
            DisplayMenu(false);
        }

        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;

            // Close button events
            Button closeButton = rootContainer.Q<Button>(CloseButtonName);
            closeButton.RegisterCallback<MouseOverEvent>((evt) =>
            {
                closeButton.style.backgroundImage = new StyleBackground(closeButtonWhite);
            });

            closeButton.RegisterCallback<MouseOutEvent>((evt) =>
            {
                closeButton.style.backgroundImage = new StyleBackground(closeButtonBlack);
            });

            closeButton.clicked += () =>
            {
                CloseButtonPressed?.Invoke();
                DisplayMenu(false);
            };
            // Invoke the event to initialize the menu
            MenuInitialized?.Invoke(rootContainer);
        }
    }
}

