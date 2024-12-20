using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{

    /// <summary>
    ///     Handles the dialog displayed after requesting "Supervisor Feedback" in order to
    ///     prompt learners to check their work.
    /// </summary>
    public class ReminderDialogController : MenuController
    {
        // Events
        public UnityEvent CloseButtonPressed = new();

        public UnityEvent ConfirmButtonPressed = new();

        public override void Initialize()
        {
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
        }
    }
}
