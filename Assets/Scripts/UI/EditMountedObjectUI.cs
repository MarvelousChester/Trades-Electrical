using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    /// <summary>
    ///     This class is a MonoBehaviour that manages the UI and behaviour of the Edit Mounted Object UI in our
    ///     simulation.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class EditMountedObjectUI : MonoBehaviour
    {
        // Serialized Unity Events
        [field: SerializeField] public UnityEvent<VisualElement> DialogInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent DialogOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent DialogClosed { get; private set; } = new();
        [field: SerializeField] public UnityEvent MoveButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent ReplaceButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent CancelButtonPressed { get; private set; } = new();

        // Utility variables
        private VisualElement rootElement;
        private Button btnMove;
        private Button btnReplace;
        private Button btnCancel;

        private const string MoveButtonName = "BtnMove";
        private const string ReplaceButtonName = "BtnReplace";
        private const string CancelButtonName = "BtnCancel";

        private readonly Color lightOrange = new(1.0f, 0.753f, 0.035f, 1.0f);
        private readonly Color lightGrey = new(0.4150943f, 0.4150943f, 0.4150943f);

        private bool shouldEnableMoveButton = true;
        private bool shouldEnableReplaceButton = true;
        private bool shouldEnableCancelButton = true;

        /// <summary>
        ///     Handles the MonoBehavior.Start Event to initialize UI elements
        ///     and hide the menu.
        /// </summary>
        private void Start()
        {
            InitUI();
            Display(false);
        }

        /// <summary>
        ///     Displays or hides the menu based on the provided boolean value.
        ///     Invoked by:
        ///     <see cref="EditMountedObject.StartEditing" />
        ///     <see cref="EditMountedObject.hideEditDialog" />
        /// </summary>
        /// <param name="display">True to display the menu, false to hide it.</param>
        public void Display(bool display)
        {
            if (display)
            {
                rootElement.style.display = DisplayStyle.Flex;
                DialogOpened?.Invoke();
            }
            else
            {
                rootElement.style.display = DisplayStyle.None;
                DialogClosed?.Invoke();
            }
        }

        /// <summary>
        ///     Sets the text of the Move button.
        ///     Invoked by <see cref="EditMountedObject.UpdateMoveButtonText" />
        /// </summary>
        /// <param name="text">The new text to be displayed on the Move button.</param>
        public void SetMoveButtonText(string text)
        {
            Label moveText = btnMove.Q<Label>("Text");
            moveText.text = text;
        }

        /// <summary>
        ///     Sets the text of the Replace button.
        ///     Invoked by <see cref="EditMountedObject.UpdateReplaceButtonText" />
        /// </summary>
        /// <param name="text">The new text to be displayed on the Replace button.</param>
        public void SetReplaceButtonText(string text)
        {
            Label replaceText = btnReplace.Q<Label>("Text");
            replaceText.text = text;
        }

        /// <summary>
        ///     Enables or deactivates the Move button and updates the overall UI state
        ///     Invoked by <see cref="EditMountedObject.SetEnabledMoveButton" />
        /// </summary>
        /// <param name="shouldEnable">True to enable the Move button, False to deactivate it.</param>
        public void SetEnabledMoveButton(bool shouldEnable)
        {
            shouldEnableMoveButton = shouldEnable;
            btnMove.SetEnabled(shouldEnable);
            UpdateUIState();
        }

        /// <summary>
        ///     Enables or deactivates the Replace button and updates the overall UI state
        ///     Invoked by <see cref="EditMountedObject.SetEnabledReplaceButton" />
        /// </summary>
        /// <param name="shouldEnable">True to enable the Replace button, False to deactivate it.</param>
        public void SetEnabledReplaceButton(bool shouldEnable)
        {
            shouldEnableReplaceButton = shouldEnable;
            btnReplace.SetEnabled(shouldEnable);
            UpdateUIState();
        }

        /// <summary>
        ///     Enables or deactivates the Cancel button and updates the overall UI state
        ///     Invoked by <see cref="EditMountedObject.SetEnabledCancelButton" />
        /// </summary>
        /// <param name="shouldEnable">True to enable the Cancel button, False to deactivate it.</param>
        public void SetEnabledCancelButton(bool shouldEnable)
        {
            shouldEnableCancelButton = shouldEnable;
            btnCancel.SetEnabled(shouldEnable);
            UpdateUIState();
        }

        /// <summary>
        ///     Initializes the user interface elements of the menu.
        /// </summary>
        private void InitUI()
        {
            rootElement = GetComponent<UIDocument>().rootVisualElement;
            DialogInitialized?.Invoke(rootElement);

            btnMove = rootElement.Q<Button>(MoveButtonName);
            SetupButton(btnMove, MoveButtonPressed);

            btnReplace = rootElement.Q<Button>(ReplaceButtonName);
            SetupButton(btnReplace, ReplaceButtonPressed);

            btnCancel = rootElement.Q<Button>(CancelButtonName);
            SetupButton(btnCancel, CancelButtonPressed);
        }

        /// <summary>
        ///     Sets up the appearance and behavior of the specified button.
        /// </summary>
        /// <param name="button">The button to be set up.</param>
        /// <param name="clickEvent">The event to be invoked when the button is clicked.</param>
        private void SetupButton(Button button, UnityEvent clickEvent)
        {
            var icon = button.Q<VisualElement>("Icon");
            var text = button.Q<Label>("Text");

            icon.style.unityBackgroundImageTintColor = Color.white;
            text.style.color = Color.white;
            UIHelper.UpdateBorderColor(button, Color.clear);

            button.RegisterCallback<MouseOverEvent>((evt) =>
            {
                UIHelper.UpdateBorderColor(button, lightOrange);
                icon.style.unityBackgroundImageTintColor = lightOrange;
                text.style.color = lightOrange;
            });

            button.RegisterCallback<MouseOutEvent>((evt) => { UpdateUIState(); });

            button.RegisterCallback<MouseDownEvent>((evt) =>
            {
                button.style.backgroundColor = lightGrey;
                UIHelper.UpdateBorderColor(button, Color.white);
                icon.style.unityBackgroundImageTintColor = Color.white;
                text.style.color = Color.white;
            }, TrickleDown.TrickleDown);

            button.clicked += () =>
            {
                button.style.backgroundColor = Color.black;
                UIHelper.UpdateBorderColor(button, lightOrange);
                icon.style.unityBackgroundImageTintColor = lightOrange;
                text.style.color = lightOrange;
                clickEvent?.Invoke();
            };
        }

        /// <summary>
        ///     Updates the visual appearance of the Replace, Move and Cancel buttons based on their
        ///     enable flag.
        /// </summary>
        private void UpdateUIState()
        {
            if (!shouldEnableReplaceButton)
            {
                UpdateDeactivatedButtonStyle(btnReplace);
            }
            else
            {
                UpdateEnabledButtonStyle(btnReplace);
            }

            if (!shouldEnableMoveButton)
            {
                UpdateDeactivatedButtonStyle(btnMove);
            }
            else
            {
                UpdateEnabledButtonStyle(btnMove);
            }

            if (!shouldEnableCancelButton)
            {
                UpdateDeactivatedButtonStyle(btnCancel);
            }
            else
            {
                UpdateEnabledButtonStyle(btnCancel);
            }
        }

        /// <summary>
        ///     Updates the appearance of the specified button to indicate that it is enabled.
        /// </summary>
        /// <param name="btn">The button to update the appearance for.</param>
        private void UpdateEnabledButtonStyle(Button btn)
        {
            var icon = btn.Q<VisualElement>("Icon");
            var text = btn.Q<Label>("Text");

            icon.style.unityBackgroundImageTintColor = Color.white;
            text.style.color = Color.white;

            UIHelper.UpdateBorderColor(btn, Color.clear);
            btn.style.backgroundColor = Color.black;
        }

        /// <summary>
        ///     Updates the appearance of the specified button to indicate that it is deactivated.
        /// </summary>
        /// <param name="btn">The button to update the appearance for.</param>
        private void UpdateDeactivatedButtonStyle(Button btn)
        {
            var icon = btn.Q<VisualElement>("Icon");
            var text = btn.Q<Label>("Text");

            icon.style.unityBackgroundImageTintColor = Color.grey;
            text.style.color = Color.grey;

            UIHelper.UpdateBorderColor(btn, Color.clear);
        }
    }
}