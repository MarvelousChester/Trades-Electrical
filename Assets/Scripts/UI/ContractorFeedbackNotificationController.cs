using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class ContractorFeedbackNotificationController : MonoBehaviour
    {
        [field: SerializeField] public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent ConfirmButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent IconButtonPressed { get; private set; } = new();

        // UI Toolkit Elements to be queried
        private VisualElement rootContainer;
        private const string ConfirmButtonName = "BtnConfirm";

        private void Start()
        {
            InitUI();
            DisplayMenu(false);
        }

        /// <summary>
        /// Invoked by <see cref="TaskHandler.allMountingTasksCompleted"/>
        /// </summary>
        /// <param name="display">flag to determine whether the menu should be displayed</param>
        public void DisplayMenu(bool display)
        {
            if (display)
            {
                rootContainer.style.display = DisplayStyle.Flex;
            }
            else
            {
                rootContainer.style.display = DisplayStyle.None;
            }
        }
        
        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;

            // Invoke the event to initialize the menu
            MenuInitialized?.Invoke(rootContainer);

            // Confirm button events
            Button btnConfirm = rootContainer.Q<Button>(ConfirmButtonName);

            btnConfirm.clicked += () =>
            {
                // Invoke the ConfirmButtonPressed event
                ConfirmButtonPressed?.Invoke();
                DisplayMenu(false);
            };
        }
    }
}