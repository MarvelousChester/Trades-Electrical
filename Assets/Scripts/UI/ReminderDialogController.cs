using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class ReminderDialogController : MonoBehaviour
    {
        [field: SerializeField]
        public UnityEvent<VisualElement> DialogInitialized { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent CloseButtonPressed { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent DialogOpened { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent DialogClosed { get; private set; } = new();
        
        [field: SerializeField]
        public UnityEvent ConfirmButtonPressed { get; private set; } = new();

        private VisualElement rootContainer;
        private VisualElement bodyMain;

        private const string ConfirmButtonName = "BtnConfirm";
        private const string CloseButtonName = "BtnClose";

        private void Start()
        {
            InitUI();
            DisplayMenu(false);
        }

        public void DisplayMenu(bool display)
        {
            if (display)
            {
                DialogOpened.Invoke();
            }
            else
            {
                DialogClosed.Invoke();
            }

            rootContainer.style.display = display ? DisplayStyle.Flex : DisplayStyle.None;
            bodyMain.style.display = DisplayStyle.Flex;
        }

        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            DialogInitialized?.Invoke(rootContainer);
            bodyMain = rootContainer.Q<VisualElement>("BodyMain");
            Color yellow = new(1, 0.8f, 0.2f, 1);
            Color darkYellow = new(0.408f, 0.325f, 0.071f, 1);

            // Close button events
            Button closeButton = rootContainer.Q<Button>(CloseButtonName);

            closeButton.clicked += () =>
            {
                CloseButtonPressed?.Invoke();
            };

            Button confirmButton = rootContainer.Q<Button>(ConfirmButtonName);
            confirmButton.RegisterCallback<MouseOverEvent>((evt) =>
            {
                UIHelper.UpdateBorderColor(confirmButton, Color.white);  
            });

            confirmButton.RegisterCallback<MouseOutEvent>((evt) =>
            {
                UIHelper.UpdateBorderColor(confirmButton, yellow);
            });

            confirmButton.clicked += () =>
            {
                ConfirmButtonPressed?.Invoke();
            };
        }
    }

}
