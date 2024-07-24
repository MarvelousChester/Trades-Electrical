using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    [RequireComponent(typeof(UIDocument))]
    public class EditMountedObjectUI : MonoBehaviour
    {
        [field: SerializeField]
        public UnityEvent<VisualElement> DialogInitialized { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent DialogOpened { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent DialogClosed { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent MoveButtonPressed { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent ReplaceButtonPressed { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent CancelButtonPressed { get; private set; } = new();

        private const string MoveButtonName = "BtnMove";
        private const string ReplaceButtonName = "BtnReplace";
        private const string CancelButtonName = "BtnCancel";
        private readonly Color LightOrange = new(1.0f, 0.753f, 0.035f, 1.0f);
        private readonly Color LightGrey = new(0.4150943f, 0.4150943f, 0.4150943f);
        private bool shouldMoveButtonEnabled = true;
        private bool shouldReplaceButtonEnabled = true;
        private bool shouldCancelButtonEnabled = true;
        private VisualElement rootElement;
        private Button btnMove;
        private Button btnReplace;
        private Button btnCancel;

        private void Start()
        {
            InitUI();
            Display(false);
        }

        /// <summary>
        /// Invoked by:
        /// <see cref="EditMountedObject.StartEditing"/>
        /// <see cref="EditMountedObject.hideEditDialog"/>
        /// </summary>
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
        /// Invoked by <see cref="EditMountedObject.UpdateMoveButtonText"/>
        /// </summary>
        public void SetMoveButtonText(string text)
        {
            Label moveText = btnMove.Q<Label>("Text");
            moveText.text = text;
        }

        /// <summary>
        /// Invoked by <see cref="EditMountedObject.UpdateReplaceButtonText"/>
        /// </summary>
        public void SetReplaceButtonText(string text)
        {
            Label replaceText = btnReplace.Q<Label>("Text");
            replaceText.text = text;
        }

        public void SetCancelButtonText(string text)
        {
            Label cancelText = btnReplace.Q<Label>("Text");
            cancelText.text = text;
        }

        /// <summary>
        /// Invoked by <see cref="EditMountedObject.SetEnabledMoveButton"/>
        /// </summary>
        public void SetEnabledMoveButton(bool shouldEnable)
        {
            shouldMoveButtonEnabled = shouldEnable;
            btnMove.SetEnabled(shouldEnable);
            UpdateButtonColor();
        }

        /// <summary>
        /// Invoked by <see cref="EditMountedObject.SetEnabledReplaceButton"/>
        /// </summary>
        public void SetEnabledReplaceButton(bool shouldEnable)
        {
            shouldReplaceButtonEnabled = shouldEnable;
            btnReplace.SetEnabled(shouldEnable);
            UpdateButtonColor();
        }

        public void SetEnabledCancelButton(bool shouldEnable)
        {
            shouldCancelButtonEnabled = shouldEnable;
            btnReplace.SetEnabled(shouldEnable);
            UpdateButtonColor();
        }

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

        private void SetupButton(Button button, UnityEvent clickEvent)
        {
            VisualElement icon = button.Q<VisualElement>("Icon");
            Label text = button.Q<Label>("Text");

            icon.style.unityBackgroundImageTintColor = Color.white;
            text.style.color = Color.white;
            UIHelper.UpdateBorderColor(button, Color.clear);

            button.RegisterCallback<MouseOverEvent>((evt) =>
            {
                UIHelper.UpdateBorderColor(button, LightOrange);
                icon.style.unityBackgroundImageTintColor = LightOrange;
                text.style.color = LightOrange;
            });

            button.RegisterCallback<MouseOutEvent>((evt) =>
            {
                UpdateButtonColor();
            });

            button.RegisterCallback<MouseDownEvent>((evt) =>
            {
                button.style.backgroundColor = LightGrey;
                UIHelper.UpdateBorderColor(button, Color.white);
                icon.style.unityBackgroundImageTintColor = Color.white;
                text.style.color = Color.white;
            }, TrickleDown.TrickleDown);

            button.clicked += () =>
            {
                button.style.backgroundColor = Color.black;
                UIHelper.UpdateBorderColor(button, LightOrange);
                icon.style.unityBackgroundImageTintColor = LightOrange;
                text.style.color = LightOrange;
                clickEvent?.Invoke();
            };
        }

        private void UpdateButtonColor()
        {
            if (!shouldReplaceButtonEnabled)
            {
                VisualElement icon = btnReplace.Q<VisualElement>("Icon");
                Label text = btnReplace.Q<Label>("Text");
                icon.style.unityBackgroundImageTintColor = Color.grey;
                text.style.color = Color.grey;
                UIHelper.UpdateBorderColor(btnReplace, Color.clear);
            }
            else
            {
                VisualElement icon = btnReplace.Q<VisualElement>("Icon");
                Label text = btnReplace.Q<Label>("Text");
                icon.style.unityBackgroundImageTintColor = Color.white;
                text.style.color = Color.white;
                UIHelper.UpdateBorderColor(btnReplace, Color.clear);
                btnReplace.style.backgroundColor = Color.black;
            }

            if (!shouldMoveButtonEnabled)
            {
                VisualElement icon = btnMove.Q<VisualElement>("Icon");
                Label text = btnMove.Q<Label>("Text");
                icon.style.unityBackgroundImageTintColor = Color.grey;
                text.style.color = Color.grey;
                UIHelper.UpdateBorderColor(btnMove, Color.clear);
            }
            else
            {
                VisualElement icon = btnMove.Q<VisualElement>("Icon");
                Label text = btnMove.Q<Label>("Text");
                icon.style.unityBackgroundImageTintColor = Color.white;
                text.style.color = Color.white;
                UIHelper.UpdateBorderColor(btnMove, Color.clear);
                btnMove.style.backgroundColor = Color.black;
            }

            if (!shouldCancelButtonEnabled)
            {
                VisualElement icon = btnCancel.Q<VisualElement>("Icon");
                Label text = btnCancel.Q<Label>("Text");
                icon.style.unityBackgroundImageTintColor = Color.grey;
                text.style.color = Color.grey;
                UIHelper.UpdateBorderColor(btnCancel, Color.clear);
                Debug.Log("not enabled");
            }
            else
            {
                VisualElement icon = btnCancel.Q<VisualElement>("Icon");
                Label text = btnCancel.Q<Label>("Text");
                icon.style.unityBackgroundImageTintColor = Color.white;
                text.style.color = Color.white;
                UIHelper.UpdateBorderColor(btnCancel, Color.clear);
                btnCancel.style.backgroundColor = Color.black;
            }
        }
    }
}
