using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class ReminderDialogController : MenuController
    {
        // Events
        public UnityEvent CloseButtonPressed = new();

        public UnityEvent ConfirmButtonPressed = new();

        public override void Initialize()
        {
            Color yellow = new(1, 0.8f, 0.2f, 1);

            // Close button events
            Button closeButton = Root.Q<Button>(UIHelper.CloseButtonId);

            closeButton.clicked += () =>
            {
                CloseButtonPressed?.Invoke();
                Display(false);
            };

            Button confirmButton = Root.Q<Button>(UIHelper.ConfirmButtonId);

            confirmButton.clicked += () =>
            {
                ConfirmButtonPressed?.Invoke();
                Display(false);
            };

            // TODO: Use style selectors
            confirmButton.RegisterCallback<MouseOverEvent>((evt) =>
            {
                UIHelper.UpdateBorderColor(confirmButton, Color.white);
            });

            confirmButton.RegisterCallback<MouseOutEvent>((evt) =>
            {
                UIHelper.UpdateBorderColor(confirmButton, yellow);
            });
        }
    }
}
