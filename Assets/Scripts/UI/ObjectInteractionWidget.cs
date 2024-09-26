using System;
using System.Collections.Generic;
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
    public class ObjectInteractionWidget : MonoBehaviour
    {
        // Serialized Unity Events
        [field: SerializeField] public UnityEvent<VisualElement> DialogInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent WidgetOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent WidgetClosed { get; private set; } = new();

        public enum ButtonType
        {
            Move,
            Replace,
            GoBack,
        }

        private const string MoveButtonName = "BtnMove";
        private const string ReplaceButtonName = "BtnReplace";
        private const string GoBackButtonName = "BtnGoBack";

        // Utility variables
        private VisualElement rootElement;
        private Button btnMove;
        private Button btnReplace;
        private Button btnGoBack;

        private readonly Dictionary<Button, Action> addedButtons = new();

        private readonly Color lightOrange = new(1.0f, 0.753f, 0.035f, 1.0f);
        private readonly Color lightGrey = new(0.4150943f, 0.4150943f, 0.4150943f);

        /// <summary>
        ///     Handles the MonoBehavior.Start Event to initialize UI elements
        ///     and hide the menu.
        /// </summary>
        private void Start()
        {
            InitUI();
            rootElement.style.display = DisplayStyle.None;
        }

        public void Open()
        {
            rootElement.style.display = DisplayStyle.Flex;
            WidgetOpened?.Invoke();
        }

        public void Close()
        {
            rootElement.style.display = DisplayStyle.None;
            ResetButtons();
            WidgetClosed?.Invoke();
        }

        public void Hide()
        {
            rootElement.style.display = DisplayStyle.None;
        }

        public void AddButton(ButtonType type, Action callback)
        {
            Button button = GetButtonFromType(type);
            button.clicked += callback;
        
            addedButtons.TryAdd(button, callback);
            button.style.display = DisplayStyle.Flex;
        }

        public void SetButtonText(ButtonType type, string text)
        {
            Button button = GetButtonFromType(type);
            if (!addedButtons.ContainsKey(button))
            {
                Debug.LogWarning($"Add {type.ToString()} button before setting text");
                return;
            }

            Label buttonLabel = button.Q<Label>("Text");
            buttonLabel.text = text;
        }

        public void SetButtonEnabled(ButtonType type, bool enable)
        {
            Button button = GetButtonFromType(type);
            if (!addedButtons.ContainsKey(button))
            {
                Debug.LogWarning($"Add {type.ToString()} button before setting it enable/disable");
                return;
            }

            button.SetEnabled(enable);
            UpdateUIState();
        }

        private void ResetButtons()
        {
            if (addedButtons.Count == 0)
            {
                return;
            }

            foreach (var (button, callback) in addedButtons)
            {
                // Unsubscribe from subscribed button click events
                button.clicked -= callback;
                // Hide each button
                button.style.display = DisplayStyle.None;
                button.SetEnabled(true);
            }
            addedButtons.Clear();
        }

        private Button GetButtonFromType(ButtonType type)
        {
            return type switch
            {
                ButtonType.Move => btnMove,
                ButtonType.Replace => btnReplace,
                ButtonType.GoBack => btnGoBack,
                _ => null
            };
        }

        /// <summary>
        ///     Initializes the user interface elements of the menu.
        /// </summary>
        private void InitUI()
        {
            rootElement = GetComponent<UIDocument>().rootVisualElement;
            DialogInitialized?.Invoke(rootElement);

            btnMove = rootElement.Q<Button>(MoveButtonName);
            SetupButton(btnMove);
            btnReplace = rootElement.Q<Button>(ReplaceButtonName);
            SetupButton(btnReplace);
            btnGoBack = rootElement.Q<Button>(GoBackButtonName);
            SetupButton(btnGoBack);
        }

        /// <summary>
        ///     Sets up the appearance and behavior of the specified button.
        /// </summary>
        /// <param name="button">The button to be set up.</param>
        /// <param name="clickEvent">The event to be invoked when the button is clicked.</param>
        private void SetupButton(Button button)
        {
            // Hide each button initially
            button.style.display = DisplayStyle.None;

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

                Close();
            };
        }

        /// <summary>
        ///     Updates the visual appearance of the Replace, Move and Cancel buttons based on their
        ///     enable flag.
        /// </summary>
        private void UpdateUIState()
        {
            if (!btnReplace.enabledSelf)
            {
                UpdateDeactivatedButtonStyle(btnReplace);
            }
            else
            {
                UpdateEnabledButtonStyle(btnReplace);
            }

            if (!btnMove.enabledSelf)
            {
                UpdateDeactivatedButtonStyle(btnMove);
            }
            else
            {
                UpdateEnabledButtonStyle(btnMove);
            }

            if (!btnGoBack.enabledSelf)
            {
                UpdateDeactivatedButtonStyle(btnGoBack);
            }
            else
            {
                UpdateEnabledButtonStyle(btnGoBack);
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