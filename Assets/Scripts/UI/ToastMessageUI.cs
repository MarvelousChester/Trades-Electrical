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

        private ToastMessageType toastType;

        private Label msgLabel;
        private VisualElement rootElement;

        private VisualElement infoIcon;
        private VisualElement successIcon;
        private VisualElement errorIcon;
        private VisualElement messageContainer;
        private VisualElement bodyMain;

        private string toastMessage;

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

        //used by other controllers in events
        public void Display(bool status)
        {
            Display(toastType, toastMessage, status);
        }

        public void SetToastMessage(string message)
        {
            toastMessage = message;
        }

        public void SetToastMsgType(ToastMessageType type)
        {
            toastType = type;
        }

        //used within the class
        private void Display(ToastMessageType MsgType, string message, bool status)
        {
            HideVisualComponents();

            if (status)
            {
                msgLabel.text = message;
                if (MsgType == ToastMessageType.Error)
                {
                    bodyMain.style.backgroundColor = Red;
                    errorIcon.style.display = DisplayStyle.Flex;
                }
                else if (MsgType == ToastMessageType.Success)
                {
                    bodyMain.style.backgroundColor = Green;
                    successIcon.style.display = DisplayStyle.Flex;
                }
                else if (MsgType == ToastMessageType.Info)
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
    }

}
