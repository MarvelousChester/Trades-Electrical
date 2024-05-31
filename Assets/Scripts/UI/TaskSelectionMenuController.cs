using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class TaskSelectionMenuController : MonoBehaviour
    {

        [field: SerializeField]
        public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();

        [SerializeField]
        private Sprite closeButtonBlack;
        [SerializeField]
        private Sprite closeButtonWhite;

        [SerializeField]
        private UnityEvent closeButtonPressed = new();
        public UnityEvent CloseButtonPressed { get => closeButtonPressed; }

        [SerializeField]
        private UnityEvent selectAndMountBoxesButtonPressed = new();
        public UnityEvent SelectAndMountBoxesButtonPressed { get => selectAndMountBoxesButtonPressed; }

        [SerializeField]
        private UnityEvent runSupplyCableButtonPressed = new();
        public UnityEvent RunSupplyCableButtonPressed { get => runSupplyCableButtonPressed; }

        [SerializeField]
        private UnityEvent installDevicesButtonPressed = new();
        public UnityEvent InstallDevicesButtonPressed { get => installDevicesButtonPressed; }

        [SerializeField]
        private UnityEvent menuOpened = new();
        public UnityEvent MenuOpened { get => menuOpened; }

        [SerializeField]
        private UnityEvent menuClosed = new();
        public UnityEvent MenuClosed { get => menuClosed; }

        private VisualElement rootContainer;
        private VisualElement bodyMain;

        private const string CloseButtonName = "BtnClose";
        private const string SelectAndMountBoxesButtonName = "BtnSelectAndMountBoxes";
        private const string RunSupplyCableButtonName = "BtnRunSupplyCable";
        private const string InstallDevicesButtonName = "BtnInstallDevices";
        private readonly Color amber = new(1.0f, 0.753f, 0.035f, 1.0f);

        // Start is called before the first frame update
        void Start()
        {
            InitUI();
            DisplayMenu(false);
        }

        public void DisplayMenu(bool display)
        {
            if(display)
            {
                MenuOpened.Invoke();
            }
            else
            {
                MenuClosed.Invoke();
            }

            rootContainer.style.display = display ? DisplayStyle.Flex : DisplayStyle.None;
            bodyMain.style.display = DisplayStyle.Flex;
        }

        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            MenuInitialized?.Invoke(rootContainer);
            bodyMain = rootContainer.Q<VisualElement>("WindowContainer");

            // Close button events
            Button closeButton = rootContainer.Q<Button>(CloseButtonName);
            closeButton.RegisterCallback<MouseOverEvent>((evt) =>
            {
                closeButton.style.backgroundImage = new StyleBackground(closeButtonWhite);
            });

            closeButton.RegisterCallback<MouseOutEvent>((evt) =>
            {
                closeButton.style.backgroundImage = new StyleBackground(closeButtonBlack);
            });

            closeButton.clicked += () =>
            {
                closeButtonPressed?.Invoke();
                DisplayMenu(false);
            };

            Button selectAndMountBoxesButton = rootContainer.Q<Button>(SelectAndMountBoxesButtonName);
            selectAndMountBoxesButton.RegisterCallback<MouseOverEvent>(evt =>
            {
                UIHelper.UpdateBorderColor(selectAndMountBoxesButton, amber);
            });

            selectAndMountBoxesButton.RegisterCallback<MouseOutEvent>(evt =>
            {
                UIHelper.UpdateBorderColor(selectAndMountBoxesButton, Color.black);
            });

            selectAndMountBoxesButton.clicked += () =>
            {
                SelectAndMountBoxesButtonPressed.Invoke();
                DisplayMenu(false);
            };

            Button runSupplyCableButton = rootContainer.Q<Button>(RunSupplyCableButtonName);
            // TODO: Enable when integrating this task
            runSupplyCableButton.Q<Button>().SetEnabled(false);
            runSupplyCableButton.RegisterCallback<MouseOverEvent>(evt =>
            {
                UIHelper.UpdateBorderColor(runSupplyCableButton, amber);
            });

            runSupplyCableButton.RegisterCallback<MouseOutEvent>(evt =>
            {
                UIHelper.UpdateBorderColor(runSupplyCableButton, Color.black);
            });

            runSupplyCableButton.clicked += () =>
            {
                RunSupplyCableButtonPressed.Invoke();
                DisplayMenu(false);
            };

            Button installDevicesButton = rootContainer.Q<Button>(InstallDevicesButtonName);
            // TODO: Enable when integrating this task
            installDevicesButton.Q<Button>().SetEnabled(false);
            installDevicesButton.RegisterCallback<MouseOverEvent>(evt =>
            {
                UIHelper.UpdateBorderColor(installDevicesButton, amber);
            });

            installDevicesButton.RegisterCallback<MouseOutEvent>(evt =>
            {
                UIHelper.UpdateBorderColor(installDevicesButton, Color.black);
            });

            installDevicesButton.clicked += () =>
            {
                InstallDevicesButtonPressed.Invoke();
                DisplayMenu(false);
            };
        }
    }
}
