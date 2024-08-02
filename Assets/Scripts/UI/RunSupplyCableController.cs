using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class RunSupplyCableController : MonoBehaviour
    {
        //events:
        [field: SerializeField] public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuClosed { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent BackButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent ConnectCablesButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent ShowCableQuiz { get; private set; } = new();
        [field: SerializeField] public UnityEvent TerminateCablesButtonPressed { get; private set; } = new();

        public bool IsCableQuizCompleted
        {
            set
            {
                if (value)
                {
                    SwapButtonFunctionality(buttonName: ConnectCablesToBoxName,
                        oldFunctionality: HandleShowCableQuizEvent,
                        newFunctionality: HandleConnectCableButtonPressedEvent);
                }
            }
        }

        //private serialized field variables:
        [SerializeField] private Sprite closeButtonBlack;
        [SerializeField] private Sprite closeButtonWhite;
        [SerializeField] private Sprite backButtonBlack;
        [SerializeField] private Sprite backButtonWhite;

        //private variables:
        private VisualElement rootContainer;
        private VisualElement bodyMain;
        private const string CloseButtonName = "BtnClose";
        private const string BackButtonName = "BtnBack";
        private const string ConnectCablesToBoxName = "BtnConnectCablesToBoxes";
        private const string TerminateCablesInBoxName = "BtnTerminateCables";
        private const string NotAvailableName = "LabelStatusNotAvailable";
        private const string InProgressName = "LabelStatusInProgress";
        private const string NextTaskName = "LabelStatusNextTask";
        private const string CompleteStatusName = "LabelStatusComplete";
        
        // Buttons
        private Button terminateCablesBtn;
        private Button connectCablesBtn;
        
        private readonly Color amber = new(1.0f, 0.753f, 0.035f, 1.0f);

        void Start()
        {
            InitUI();
            DisplayMenu(false);
        }

        public void DisplayMenu(bool display)
        {
            if (display)
            {
                MenuOpened.Invoke();
                rootContainer.style.display = DisplayStyle.Flex;

                // TODO: Remove this when we have this functionality
                Button terminateCablesBtn = rootContainer.Q<Button>(TerminateCablesInBoxName);
                terminateCablesBtn.SetEnabled(false);
            }
            else
            {
                MenuClosed.Invoke();
                rootContainer.style.display = DisplayStyle.None;
            }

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
                CloseButtonPressed?.Invoke();
                DisplayMenu(false);
            };

            // Back button events
            Button backButton = rootContainer.Q<Button>(BackButtonName);
            backButton.RegisterCallback<MouseOverEvent>((evt) =>
            {
                backButton.style.backgroundImage = new StyleBackground(backButtonWhite);
            });

            backButton.RegisterCallback<MouseOutEvent>((evt) =>
            {
                backButton.style.backgroundImage = new StyleBackground(backButtonBlack);
            });

            backButton.clicked += () =>
            {
                BackButtonPressed?.Invoke();
                DisplayMenu(false);
            };

            //connect cables to box button
            connectCablesBtn = rootContainer.Q<Button>(ConnectCablesToBoxName);
            connectCablesBtn.RegisterCallback<MouseOverEvent>(evt =>
            {
                UIHelper.UpdateBorderColor(connectCablesBtn, amber);
            });

            connectCablesBtn.RegisterCallback<MouseOutEvent>(evt =>
            {
                UIHelper.UpdateBorderColor(connectCablesBtn, Color.black);
            });

            connectCablesBtn.clicked += HandleShowCableQuizEvent;

            //terminate cables in box button
            terminateCablesBtn = rootContainer.Q<Button>(TerminateCablesInBoxName);
            terminateCablesBtn.RegisterCallback<MouseOverEvent>(evt =>
            {
                UIHelper.UpdateBorderColor(terminateCablesBtn, amber);
            });

            terminateCablesBtn.RegisterCallback<MouseOutEvent>(evt =>
            {
                UIHelper.UpdateBorderColor(terminateCablesBtn, Color.black);
            });

            terminateCablesBtn.clicked += () =>
            {
                TerminateCablesButtonPressed?.Invoke();
                DisplayMenu(false);
            };
        }

        private void SwapButtonFunctionality(string buttonName, Action oldFunctionality, Action newFunctionality)
        {
            Button button = rootContainer.Q<Button>(buttonName);

            // Given that the `clicked` Action works with delegates (add/remove) we need to remove the old functionality,
            // then add the new one
            button.clicked -= newFunctionality; // Ensure that there is no duplicate functionality
            button.clicked -= oldFunctionality;
            button.clicked += newFunctionality;
        }

        private void HandleConnectCableButtonPressedEvent()
        {
            ConnectCablesButtonPressed?.Invoke();
            DisplayMenu(false);
        }

        private void HandleShowCableQuizEvent()
        {
            ShowCableQuiz?.Invoke();
            DisplayMenu(false);
        }

        [field: SerializeField] public int SupplyCableToBoxesTotalTasks { get; private set; }
        [field: SerializeField] public int TerminateCableTotalTasks { get; private set; }

        private readonly string taskNumberStatusLabelName = "TaskCount";
        
        /// <summary>
        /// Invoked by <see cref="TaskHandler.OnCableMounted"/>
        /// </summary>
        public void UpdateSupplyToBoxesCompleteTasksNum(int tasksCompleted)
        {
            Label label = connectCablesBtn.Q<Label>(taskNumberStatusLabelName);
            label.text = $"Tasks Done: {tasksCompleted}/{SupplyCableToBoxesTotalTasks}";
        }

        public void UpdateTerminateCompleteTasksNum(int tasksCompleted)
        {
            Label label = terminateCablesBtn.Q<Label>(taskNumberStatusLabelName);
            label.text = $"Tasks Done: {tasksCompleted}/{TerminateCableTotalTasks}";
        }
        
        public void SetConnectCablesToInProgress()
        {
            Button connectCablesBtn = rootContainer.Q<Button>(ConnectCablesToBoxName);
            SetButtonToInProgress(connectCablesBtn);
        }

        public void SetTerminateCablesToInProgress()
        {
            Button terminateCablesBtn = rootContainer.Q<Button>(TerminateCablesInBoxName);
            SetButtonToInProgress(terminateCablesBtn);
        }

        public void SetConnectCablesToComplete()
        {
            Button connectCablesBtn = rootContainer.Q<Button>(ConnectCablesToBoxName);
            SetButtonToComplete(connectCablesBtn);
        }

        public void SetTerminateCablesToComplete()
        {
            Button terminateCablesBtn = rootContainer.Q<Button>(TerminateCablesInBoxName);
            SetButtonToComplete(terminateCablesBtn);
        }

        private void SetButtonToComplete(Button button)
        {
            button.Q<VisualElement>(NextTaskName).style.display = DisplayStyle.None;
            button.Q<VisualElement>(NotAvailableName).style.display = DisplayStyle.None;
            button.Q<VisualElement>(CompleteStatusName).style.display = DisplayStyle.Flex;
            button.Q<VisualElement>(InProgressName).style.display = DisplayStyle.None;
            button.SetEnabled(true);
        }

        private void SetButtonToInProgress(Button button)
        {
            button.Q<VisualElement>(NextTaskName).style.display = DisplayStyle.None;
            button.Q<VisualElement>(NotAvailableName).style.display = DisplayStyle.None;
            button.Q<VisualElement>(CompleteStatusName).style.display = DisplayStyle.None;
            button.Q<VisualElement>(InProgressName).style.display = DisplayStyle.Flex;
            button.SetEnabled(true);
        }
    }
}