using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public enum ToastMessageType
    {
        Error,
        Success,
        Info
    }

    [RequireComponent(typeof(UIDocument))]
    public class ToastMessageUI : MonoBehaviour
    {
        [field: SerializeField] public UnityEvent<VisualElement> ToastInitialized { get; private set; } = new();

        private Label msgLabel;
        private VisualElement rootElement;

        private VisualElement infoIcon;
        private VisualElement successIcon;
        private VisualElement errorIcon;
        private VisualElement messageContainer;
        private VisualElement bodyMain;

        private readonly Color Red = new(0.69f, 0.0f, 0.125f, 1.0f);
        private readonly Color Green = new(0.29f, 0.75f, 0.49f, 1.0f);
        private readonly Color Blue = new(0.02f, 0.44f, 0.87f, 1.0f);

        private void Start()
        {
            rootElement = GetComponent<UIDocument>().rootVisualElement;
            ToastInitialized?.Invoke(rootElement);
            msgLabel = rootElement.Q<Label>("Message");
            infoIcon = rootElement.Q<VisualElement>("InfoIcon");
            errorIcon = rootElement.Q<VisualElement>("ErrorIcon");
            successIcon = rootElement.Q<VisualElement>("SuccessIcon");
            messageContainer = rootElement.Q<VisualElement>("Container");
            bodyMain = rootElement.Q<VisualElement>("BodyMain");
            HideVisualComponents();
        }

        /// <summary>
        /// Display a toast message with or without a timeout
        /// </summary>
        /// <param name="type">Toast message type</param>
        /// <param name="message">Message text</param>
        /// <param name="timeout">
        /// Timeout value in seconds. Any negative value will not auto
        /// hide the toast. <see cref="Hide"/> must be called to hide in this case.</param>
        public void Show(ToastMessageType type, string message, float timeout = 5f)
        {
            Display(type, message, timeout);
        }

        /// <summary>
        /// Hide the toast message
        /// </summary>
        public void Hide()
        {
            HideVisualComponents();
        }

        //used within the class
        private void Display(ToastMessageType msgType, string message, float timeout)
        {
            if (timeout > 0)
            {
                StartCoroutine(HideAfterTimeout(timeout));
            }

            msgLabel.text = message;
            if (msgType == ToastMessageType.Error)
            {
                bodyMain.style.backgroundColor = Red;
                errorIcon.style.display = DisplayStyle.Flex;
            }
            else if (msgType == ToastMessageType.Success)
            {
                bodyMain.style.backgroundColor = Green;
                successIcon.style.display = DisplayStyle.Flex;
            }
            else if (msgType == ToastMessageType.Info)
            {
                bodyMain.style.backgroundColor = Blue;
                infoIcon.style.display = DisplayStyle.Flex;
            }
            else
            {
                return;
            }

            rootElement.style.display = DisplayStyle.Flex;
            msgLabel.style.display = DisplayStyle.Flex;
            messageContainer.style.display = DisplayStyle.Flex;
        }

        private void HideVisualComponents()
        {
            //set all icons to not display
            infoIcon.style.display = DisplayStyle.None;
            successIcon.style.display = DisplayStyle.None;
            errorIcon.style.display = DisplayStyle.None;

            //set text to not display
            msgLabel.style.display = DisplayStyle.None;

            //set container to not display
            rootElement.style.display = DisplayStyle.None;
            messageContainer.style.display = DisplayStyle.None;
        }
        
        private IEnumerator HideAfterTimeout(float timeout)
        {
            yield return new WaitForSeconds(timeout);
            HideVisualComponents();
        }
    }
}
