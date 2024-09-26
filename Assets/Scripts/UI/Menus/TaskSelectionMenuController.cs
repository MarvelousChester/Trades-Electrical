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
        Unavailable,
        Available
    }
    
    public class TaskSelectionMenuController : MenuController
    {
        // TODO move these strings to UIHelper since they will be used in multiple elements
        private const string StatusNotAvailable = "NOT AVAILABLE";
        private const string StatusInProgress = "IN PROGRESS";
        private const string StatusComplete = "COMPLETE";
        private const string StatusAvailable = "AVAILABLE";

        // Id Labels
        private const string SelectAndMountBoxesButtonName = "BtnSelectAndMountBoxes";
        private const string RunSupplyCableButtonName = "BtnRunSupplyCable";
        private const string InstallDevicesButtonName = "BtnInstallDevices";
        private const string statusLabel = "StatusLabel";

        // These colours can ALL be applied to the relevant elements as class identifiers
        private readonly Color amber = new(1.0f, 0.753f, 0.035f, 1.0f);
        private readonly Color green = new(0.29f, 0.75f, 0.49f, 1.0f);
        private readonly Color gray = new(0.85f, 0.85f, 0.85f, 1.0f);


        // Do these need to be exposed as serialized fields? Can they be injected from another controller?
        [Description("NOTE: This is information only used during updating not initialization")]
        [field: Header("Total Tasks Numbers")]
        [field: SerializeField] public int TotalMountingTasks { get; private set; }
        [field: SerializeField] public int TotalSupplyCableTasks { get; private set; }
        [field: SerializeField] public int TotalDeviceButtonTasks { get; private set; }
        
        [field: SerializeField]
        public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();

        // TODO filter this out into a "closeable" interface? Maybe? Is this even needed?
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

        // TODO replace with parent Opened event
        [SerializeField]
        private UnityEvent menuOpened = new();
        public UnityEvent MenuOpened { get => menuOpened;  }

        // TODO replace with parent Closed event
        [SerializeField]
        private UnityEvent menuClosed = new();
        public UnityEvent MenuClosed { get => menuClosed; }

        private Button selectAndMountBoxesButton;
        private Button runSupplyCableButton;
        private Button installDevicesButton;
        

        // Start is called in the parent class


        public override void Initialize()
        {
            InitUI();   // going to replace this with the actual method contents once cleaned up
        }

        // Can be replaced with SetDisplay(bool) in parent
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

            Root.style.display = display ? DisplayStyle.Flex : DisplayStyle.None;
        }
        
        private void InitUI()
        {
            Root = GetComponent<UIDocument>().rootVisualElement;
            MenuInitialized?.Invoke(Root);

            // Configure the "Close" button
            Button closeButton = Root.Q<Button>(UIHelper.CloseButtonId);
            closeButton.clicked += () =>
            {
                closeButtonPressed?.Invoke();
                DisplayMenu(false);
            };

            selectAndMountBoxesButton = Root.Q<Button>(SelectAndMountBoxesButtonName);

            selectAndMountBoxesButton.clicked += () =>
            {
                UpdateMountingTaskBtnStatus(TaskListStatus.InProgress);
                SelectAndMountBoxesButtonPressed.Invoke();
                DisplayMenu(false);
            };

            runSupplyCableButton = Root.Q<Button>(RunSupplyCableButtonName);
            // TODO: Enable when integrating this task
            runSupplyCableButton.Q<Button>().SetEnabled(false);

            runSupplyCableButton.clicked += () =>
            {
                UpdateSupplyTaskBtnStatus(TaskListStatus.InProgress);
                RunSupplyCableButtonPressed.Invoke();
                DisplayMenu(false);
            };

            installDevicesButton = Root.Q<Button>(InstallDevicesButtonName);
            // TODO: Enable when integrating this task
            installDevicesButton.Q<Button>().SetEnabled(false);

            installDevicesButton.clicked += () =>
            {
                UpdateDeviceInstallBtnStatus(TaskListStatus.InProgress);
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
            label.text = $"{tasksCompleted} of {TotalMountingTasks} complete";
        }
        public void UpdateSupplyCableCompletedTasksNum(int tasksCompleted)
        {
            Label label = runSupplyCableButton.Q<Label>("LabelTaskCount");
            label.text = $"{tasksCompleted} of {TotalSupplyCableTasks} complete";
        }
        public void UpdateDevicesCompletedTasksNum(int tasksCompleted)
        {
            Label label = installDevicesButton.Q<Label>("LabelTaskCount");
            label.text = $"{tasksCompleted} of {TotalDeviceButtonTasks}  complete";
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
            else if (status == TaskListStatus.Available)
            {
                LabelStatusAvailable(label);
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
            label.text = StatusNotAvailable;
        }
        private void LabelStatusInProgress(Label label)
        {
            label.style.backgroundColor = amber;
            label.style.unityFontStyleAndWeight = FontStyle.Normal;
            label.text = StatusInProgress;
        }
        private void LabelStatusComplete(Label label)
        {
            label.style.backgroundColor = green;
            label.style.unityFontStyleAndWeight = FontStyle.Normal;
            label.text = StatusComplete;
        }

        private void LabelStatusAvailable(Label label)
        {
            label.style.backgroundColor = gray;
            label.style.unityFontStyleAndWeight = FontStyle.Normal;
            label.text = StatusAvailable;
        }
    }
}
