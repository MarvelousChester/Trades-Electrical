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

        private const string MoveButtonName = "BtnMove";
        private const string ReplaceButtonName = "BtnReplace";
        private readonly Color LightOrange = new(1.0f, 0.753f, 0.035f, 1.0f);
        private readonly Color LightGrey = new(0.4150943f, 0.4150943f, 0.4150943f);

        private VisualElement rootElement;
        private Button btnMove;
        private Button btnReplace;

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
        /// Invoked by <see cref="EditMountedObject.StartEditing"/>
        /// </summary>
        /// <param name="mountingTask">The MountingTask that created the object being edited</param>
        public void SetTaskText(MountingTask mountingTask)
        {
            Label moveText = btnMove.Q<Label>("Text");
            Label replaceText = btnReplace.Q<Label>("Text");

            moveText.text = $"Move {UIHelper.ToDescription(mountingTask.UserTask)}";
            replaceText.text = $"Replace {UIHelper.ToDescription(mountingTask.UserTask)}";
        }

        private void InitUI()
        {
            rootElement = GetComponent<UIDocument>().rootVisualElement;
            DialogInitialized?.Invoke(rootElement);

            btnMove = rootElement.Q<Button>(MoveButtonName);
            SetupButton(btnMove, MoveButtonPressed);

            btnReplace = rootElement.Q<Button>(ReplaceButtonName);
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
