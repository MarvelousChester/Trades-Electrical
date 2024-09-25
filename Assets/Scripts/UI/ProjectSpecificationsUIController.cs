using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class ProjectSpecificationsUIController : MenuController
    {
        [field: SerializeField] public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuClosed { get; private set; } = new();

        public void DisplayMenu(bool display)
        {
            if(display)
            {
                MenuOpened?.Invoke();
                Root.style.display = DisplayStyle.Flex;
            }
            else
            {
                MenuClosed?.Invoke();
                Root.style.display = DisplayStyle.None;
            }
        }

        // Start is called in the parent

        private void InitUI()
        {
            // Close button events
            Button closeButton = Root.Q<Button>(UIHelper.CloseButtonId);

            closeButton.clicked += () =>
            {
                CloseButtonPressed?.Invoke();
                DisplayMenu(false);
            };

            // Invoke the event to initialize the menu
            MenuInitialized?.Invoke(Root);
        }

        // TODO move code from InitUI into Initialize()
        public override void Initialize() => InitUI();
    }
}

