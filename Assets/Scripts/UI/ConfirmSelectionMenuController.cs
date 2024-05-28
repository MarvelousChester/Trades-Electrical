using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class ConfirmSelectionMenuController : MonoBehaviour
    {
        [field: SerializeField]
        public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();
        
        [SerializeField]
        private UnityEvent confirmButtonPressed = new();
        public UnityEvent ConfirmButtonPressed { get => confirmButtonPressed; }

        [SerializeField]
        private UnityEvent redoButtonPressed = new();
        public UnityEvent RedoButtonPressed { get => redoButtonPressed; }

        [SerializeField]
        private UnityEvent qMarkButtonPressed = new();
        public UnityEvent QMarkButtonPressed { get => qMarkButtonPressed; }

        [SerializeField]
        private UnityEvent menuOpened = new();
        public UnityEvent MenuOpened { get => menuOpened; }

        [SerializeField]
        private UnityEvent menuClosed = new();
        public UnityEvent MenuClosed { get => menuClosed; }

        private VisualElement rootContainer;
        private VisualElement bodyMain;

        private const string ConfirmButtonName = "BtnConfirm";
        private const string RedoButtonName = "BtnRedo";
        private const string QMarkButtonName = "BtnQMark";

        private void Start()
        {
            InitUI();
            DisplayMenu(false);
        }

        public void DisplayMenu(bool display)
        {

            if (display)
            {
                menuOpened.Invoke();
            }
            else
            {
                menuClosed.Invoke();
            }

            rootContainer.style.display = display ? DisplayStyle.Flex : DisplayStyle.None;
            bodyMain.style.display = DisplayStyle.Flex;
        }

        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            MenuInitialized?.Invoke(rootContainer);
            bodyMain = rootContainer.Q<VisualElement>("BodyMain");
            Color yellow = new(1, 0.8f, 0.2f, 1);
            Color darkYellow = new(0.408f, 0.325f, 0.071f, 1);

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
                confirmButtonPressed.Invoke();
            };

            Button redoButton = rootContainer.Q<Button>(RedoButtonName);
            redoButton.RegisterCallback<MouseOverEvent>(evt =>
            {
                redoButton.style.backgroundColor = darkYellow;
            });

            redoButton.RegisterCallback<MouseOutEvent>(evt =>
            {
                redoButton.style.backgroundColor = Color.black;
            });

            redoButton.clicked += () =>
            {
                redoButtonPressed.Invoke();
            };

            Button qMarkButton = rootContainer.Q<Button>(QMarkButtonName);
            qMarkButton.clicked += () =>
            {
                QMarkButtonPressed.Invoke();
            };
        }
    }

}
