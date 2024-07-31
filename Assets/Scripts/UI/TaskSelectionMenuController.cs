using System.ComponentModel;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public enum TaskListStatus
    {
        Complete,
        InProgress,
        Unavailable
    }
    
    public class TaskSelectionMenuController : MonoBehaviour
    {
        [Description("NOTE: This is information only used during updating not initialization")]
        [field: Header("Total Tasks Numbers")]
        [field: SerializeField] public int TotalMountingTasks { get; private set; }
        [field: SerializeField] public int TotalSupplyCableTasks { get; private set; }
        [field: SerializeField] public int TotalDeviceButtonTasks { get; private set; }
        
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
        public UnityEvent MenuOpened { get => menuOpened;  }

        [SerializeField]
        private UnityEvent menuClosed = new();
        public UnityEvent MenuClosed { get => menuClosed; }

        private VisualElement rootContainer;
        private VisualElement bodyMain;
        private Button selectAndMountBoxesButton;
        private Button runSupplyCableButton;
        private Button installDevicesButton;
        
        private const string CloseButtonName = "BtnClose";
        private const string SelectAndMountBoxesButtonName = "BtnSelectAndMountBoxes";
        private const string RunSupplyCableButtonName = "BtnRunSupplyCable";
        private const string InstallDevicesButtonName = "BtnInstallDevices";
        private const string statusLabel = "StatusLabel";
        private readonly Color amber = new(1.0f, 0.753f, 0.035f, 1.0f);
        private readonly Color green = new(0.29f, 0.75f, 0.49f, 1.0f);
        private readonly Color gray = new(0.85f, 0.85f, 0.85f, 1.0f);
        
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

            selectAndMountBoxesButton = rootContainer.Q<Button>(SelectAndMountBoxesButtonName);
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

            runSupplyCableButton = rootContainer.Q<Button>(RunSupplyCableButtonName);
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

            installDevicesButton = rootContainer.Q<Button>(InstallDevicesButtonName);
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
        
         // Toggle Button Methods
         public void SetSelectAndMountBtnEnabled(bool status)
         {
             selectAndMountBoxesButton.SetEnabled(false);
         }
        public void SetSupplyCableBtnEnabled(bool status)
        {
            runSupplyCableButton.Q<Button>().SetEnabled(true);
        }
        public void SetDeviceBoxBtnEnabled(bool status)
        {
            installDevicesButton.Q<Button>().SetEnabled(false);
        }


        
        // Update Task Completion Numbers
        public void UpdateMountingCompleteTasksNum(int tasksCompleted)
        {
            Label label = selectAndMountBoxesButton.Q<Label>("LabelTaskCount");
            label.text = $"Tasks Done: {tasksCompleted}/{TotalMountingTasks}";
        }
        public void UpdateSupplyCableCompletedTasksNum(int tasksCompleted)
        {
            Label label = runSupplyCableButton.Q<Label>("LabelTaskCount");
            label.text = $"Tasks Done: {tasksCompleted}/{TotalSupplyCableTasks}";
        }
        public void UpdateDevicesCompletedTasksNum(int tasksCompleted)
        {
            Label label = installDevicesButton.Q<Label>("LabelTaskCount");
            label.text = $"Tasks Done: {tasksCompleted}/{TotalDeviceButtonTasks}";
        }
        
        // Update Status Buttons
        public void UpdateMountingTaskBtnStatus(TaskListStatus status)
        { 
            Label label = selectAndMountBoxesButton.Q<Label>(statusLabel);
            UpdateLabelStatus(label, status);
        }
        public void UpdateSupplyTaskBtnStatus(TaskListStatus status)
        {            
            Label label = runSupplyCableButton.Q<Label>(statusLabel);
            UpdateLabelStatus(label, status);
        }
        public void UpdateDeviceInstallBtnStatus(TaskListStatus status)
        {
            Label label = installDevicesButton.Q<Label>(statusLabel);
            UpdateLabelStatus(label, status);
        }
        
        private void UpdateLabelStatus(Label label, TaskListStatus status)
        {
            if (status == TaskListStatus.Complete)
            {
                LabelStatusComplete(label);
            }
            else if (status == TaskListStatus.InProgress)
            {
                LabelStatusInProgress(label);
            }
            else
            {
                LabelStatusNotAvailable(label);
            }
        }
        
        private void LabelStatusNotAvailable(Label label)
        {
            label.style.backgroundColor = gray;
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            label.text = "NOT AVAILABLE";
        }
        private void LabelStatusInProgress(Label label)
        {
            label.style.backgroundColor = amber;
            label.style.unityFontStyleAndWeight = FontStyle.Normal;
            label.text = "IN PROGRESS";
        }
        private void LabelStatusComplete(Label label)
        {
            label.style.backgroundColor = green;
            label.style.unityFontStyleAndWeight = FontStyle.Normal;
            label.text = "COMPLETE";
        }
    }
    
}

