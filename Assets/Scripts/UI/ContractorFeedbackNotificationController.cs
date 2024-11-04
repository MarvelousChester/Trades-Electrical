using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class ContractorFeedbackNotificationController : MonoBehaviour
    {
        // Events
        public UnityEvent ConfirmButtonPressed = new();

        // UI Elements
        private VisualElement rootContainer;

        private void Start()
        {
            Initialize();
            DisplayMenu(false);
        }

        private void Initialize()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;

            // Confirm button events
            Button btnConfirm = rootContainer.Q<Button>(UIHelper.ConfirmButtonId);

            btnConfirm.clicked += () =>
            {
                // Invoke the ConfirmButtonPressed event
                ConfirmButtonPressed?.Invoke();
                DisplayMenu(false);
            };
        }

        /// <summary>
        ///     Invoked by <see cref="TaskHandler.allMountingTasksCompleted" />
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
    }
}