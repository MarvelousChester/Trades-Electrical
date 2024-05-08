using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    [RequireComponent(typeof(UIDocument))]
    public class EditMountedObjectUI : MonoBehaviour
    {
        [field: SerializeField]
        public UnityEvent DialogOpened { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent DialogClosed { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent MoveButtonPressed { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent ReplaceButtonPressed { get; private set; } = new();

        private const string MoveButtonName = "BtnMove";
        private const string ReplaceButtonName = "BtnReplace";
        private readonly Color LightOrange = new(1.0f, 0.753f, 0.035f, 1.0f);
        private readonly Color LightGrey = new(0.4150943f, 0.4150943f, 0.4150943f);

        private VisualElement rootElement;

        private void Start()
        {
            InitUI();
            Display(false);
        }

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

        private void InitUI()
        {
            rootElement = GetComponent<UIDocument>().rootVisualElement;

            Button btnMove = rootElement.Q<Button>(MoveButtonName);
            SetupButton(btnMove, MoveButtonPressed);

            Button btnReplace = rootElement.Q<Button>(ReplaceButtonName);
            SetupButton(btnReplace, ReplaceButtonPressed);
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
                button.style.backgroundColor = Color.black;
                UIHelper.UpdateBorderColor(button, Color.clear);
                icon.style.unityBackgroundImageTintColor = Color.white;
                text.style.color = Color.white;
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
    }
}
