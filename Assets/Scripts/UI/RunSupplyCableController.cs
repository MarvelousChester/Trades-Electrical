using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    /// <summary>
    ///     This class is a MonoBehaviour that manages the UI and behaviour of the Run Supply Cable Menu in our
    ///     simulation.
    /// </summary>
    public class RunSupplyCableController : MonoBehaviour
    {
        // Serialized Unity Events:
        [field: SerializeField] public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuClosed { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent BackButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent ConnectCablesButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent ShowCableQuiz { get; private set; } = new();
        [field: SerializeField] public UnityEvent ShowTerminateQuiz { get; private set; } = new();
        [field: SerializeField] public UnityEvent TerminateCablesButtonPressed { get; private set; } = new();

        // Serialized Fields:
        [field: SerializeField] public int SupplyCableToBoxesTotalTasks { get; private set; }
        [field: SerializeField] public int TerminateCableTotalTasks { get; private set; }

        /// <summary>
        ///     Tracks whether the cable quiz has been completed.
        ///     When set to true, swaps the functionality of the "Connect Cables to Box" button
        /// </summary>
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

        /// <summary>
        ///     Tracks whether the terminate quiz has been completed.
        ///     When set to true, swaps the functionality of the "Terminate Cables in Box" button
        /// </summary>
        public bool IsTerminateQuizCompleted
        {
            set
            {
                if (value)
                {
                    SwapButtonFunctionality(buttonName: TerminateCablesInBoxName,
                        oldFunctionality: HandleShowTerminateQuizEvent,
                        newFunctionality: HandleTerminateCablesButtonPressedEvent);
                }
            }
        }

        // Private Serialized Fields
        [SerializeField] private Sprite closeButtonBlack;
        [SerializeField] private Sprite closeButtonWhite;
        [SerializeField] private Sprite backButtonBlack;
        [SerializeField] private Sprite backButtonWhite;

        // Utility Variables
        private VisualElement rootContainer;
        private VisualElement bodyMain;

        private const string TaskNumberStatusLabelName = "TaskCount";
        private const string CloseButtonName = "BtnClose";
        private const string BackButtonName = "BtnBack";
        private const string BodyMainName = "WindowContainer";
        private const string ConnectCablesToBoxName = "BtnConnectCablesToBoxes";
        private const string TerminateCablesInBoxName = "BtnTerminateCables";
        private const string NotAvailableName = "LabelStatusNotAvailable";
        private const string InProgressName = "LabelStatusInProgress";
        private const string NextTaskName = "LabelStatusNextTask";
        private const string CompleteStatusName = "LabelStatusComplete";

        private Button terminateCablesBtn;
        private Button connectCablesBtn;

        private readonly Color amber = new(1.0f, 0.753f, 0.035f, 1.0f);

        /// <summary>
        ///     Handles the MonoBehavior.Start Event to initialize UI elements
        ///     and hide the menu.
        /// </summary>
        private void Start()
        {
            InitUI();
            DisplayMenu(false);
        }

        /// <summary>
        ///     Displays or hides the menu based on the provided boolean value.
        /// </summary>
        /// <param name="display">True to display the menu, false to hide it.</param>
        public void DisplayMenu(bool display)
        {
            if (display)
            {
                MenuOpened.Invoke();
                rootContainer.style.display = DisplayStyle.Flex;
            }
            else
            {
                MenuClosed.Invoke();
                rootContainer.style.display = DisplayStyle.None;
            }

            bodyMain.style.display = DisplayStyle.Flex;
        }


        /// <summary>
        ///     Updates the task completion status label for the Supply Cables to Boxes button.
        ///     This method is invoked by <see cref="TaskHandler.OnCableMounted" />
        /// </summary>
        /// <param name="tasksCompleted">The number of completed tasks.</param>
        public void UpdateSupplyToBoxesCompleteTasksNum(int tasksCompleted)
        {
            Label label = connectCablesBtn.Q<Label>(TaskNumberStatusLabelName);
            label.text = $"Tasks Done: {tasksCompleted}/{SupplyCableToBoxesTotalTasks}";
        }

        /// <summary>
        ///     Updates the task completion status label for the Terminate Cables in Box button.
        /// </summary>
        /// <param name="tasksCompleted">The number of completed tasks.</param>
        public void UpdateTerminateCompleteTasksNum(int tasksCompleted)
        {
            Label label = terminateCablesBtn.Q<Label>(TaskNumberStatusLabelName);
            label.text = $"Tasks Done: {tasksCompleted}/{TerminateCableTotalTasks}";
        }

        /// <summary>
        ///     Sets the enabled state of the Terminate Cables in Box button.
        /// </summary>
        /// <param name="state">The new state of the button.</param>
        public void SetTerminateCablesBtnState(bool state)
        {
            terminateCablesBtn.SetEnabled(state);
        }

        /// <summary>
        ///     Sets the Connect Cables to Box button to the In Progress state
        /// </summary>
        public void SetConnectCablesToInProgress()
        {
            SetButtonToInProgress(connectCablesBtn);
        }

        /// <summary>
        ///     Sets the Terminate Cables in Box button to the In Progress state
        /// </summary>
        public void SetTerminateCablesToInProgress()
        {
            SetButtonToInProgress(terminateCablesBtn);
        }

        /// <summary>
        ///     Sets the Connect Cables to Box button to the Complete state
        /// </summary>
        public void SetConnectCablesToComplete()
        {
            SetButtonToComplete(connectCablesBtn);
        }

        /// <summary>
        ///     Sets the Terminate Cables in Box button to the Complete State
        /// </summary>
        public void SetTerminateCablesToComplete()
        {
            SetButtonToComplete(terminateCablesBtn);
        }

        /// <summary>
        ///     Initializes the user interface elements of the menu.
        /// </summary>
        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            MenuInitialized?.Invoke(rootContainer);
            bodyMain = rootContainer.Q<VisualElement>(BodyMainName);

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

            // Connect Cables to Box button events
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

            // Terminate Cables in Box button events
            terminateCablesBtn = rootContainer.Q<Button>(TerminateCablesInBoxName);
            terminateCablesBtn.SetEnabled(false);
            terminateCablesBtn.RegisterCallback<MouseOverEvent>(evt =>
            {
                UIHelper.UpdateBorderColor(terminateCablesBtn, amber);
            });

            terminateCablesBtn.RegisterCallback<MouseOutEvent>(evt =>
            {
                UIHelper.UpdateBorderColor(terminateCablesBtn, Color.black);
            });

            terminateCablesBtn.clicked += HandleShowTerminateQuizEvent;
        }

        /// <summary>
        ///     Swaps the functionality of the specified button by replacing the old functionality with the new one using
        ///     delegates.
        /// </summary>
        /// <param name="buttonName">The name of the button</param>
        /// <param name="oldFunctionality">The old functionality to be removed from the button's click event.</param>
        /// <param name="newFunctionality">The new functionality to be added to the button's click event.</param>
        private void SwapButtonFunctionality(string buttonName, Action oldFunctionality, Action newFunctionality)
        {
            Button button = rootContainer.Q<Button>(buttonName);

            // Given that the `clicked` Action works with delegates (add/remove) we need to remove the old functionality,
            // then add the new one
            button.clicked -= newFunctionality; // Ensure that there is no duplicate functionality
            button.clicked -= oldFunctionality;
            button.clicked += newFunctionality;
        }

        /// <summary>
        ///     Handles the event when the Connect Cables to Box button is pressed and the Cable Quiz is complete
        /// </summary>
        private void HandleConnectCableButtonPressedEvent()
        {
            ConnectCablesButtonPressed?.Invoke();
            DisplayMenu(false);
        }

        /// <summary>
        ///     Handles the event when the Connect Cables to Box button is pressed and the Cable Quiz is incomplete
        /// </summary>
        private void HandleShowCableQuizEvent()
        {
            ShowCableQuiz?.Invoke();
            DisplayMenu(false);
        }

        /// <summary>
        ///     Handles the event when the Terminate Cables in Box button is pressed and the Terminate Quiz is incomplete
        /// </summary>
        private void HandleShowTerminateQuizEvent()
        {
            ShowTerminateQuiz?.Invoke();
            DisplayMenu(false);
        }

        /// <summary>
        ///     Handles the event when the Terminate Cables in Box button is pressed and the Terminate Quiz is complete
        /// </summary>
        private void HandleTerminateCablesButtonPressedEvent()
        {
            TerminateCablesButtonPressed?.Invoke();
            DisplayMenu(false);
        }

        /// <summary>
        ///     Sets the visual state of the specified button to Complete.
        ///     This method hides any other visual states, such as:
        ///     - Next Task
        ///     - Not Available
        ///     - In Progress
        /// </summary>
        /// <param name="button">The button to set the visual state for.</param>
        private void SetButtonToComplete(Button button)
        {
            button.Q<VisualElement>(NextTaskName).style.display = DisplayStyle.None;
            button.Q<VisualElement>(NotAvailableName).style.display = DisplayStyle.None;
            button.Q<VisualElement>(CompleteStatusName).style.display = DisplayStyle.Flex;
            button.Q<VisualElement>(InProgressName).style.display = DisplayStyle.None;
            button.SetEnabled(true);
        }

        /// <summary>
        ///     Sets the visual state of the specified button to In Progress.
        ///     This method hides any other visual states, such as:
        ///     - Next Task
        ///     - Not Available
        ///     - Complete
        /// </summary>
        /// <param name="button">The button to set the visual state for.</param>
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