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
    public class RunSupplyCableMenuController : WorkflowSelectionMenuController
    {
        // Serialized Fields
        [Header("Total Task Numbers")] public int SupplyCableToBoxesTotalTasks;
        public int TerminateCableTotalTasks;

        [Header("Run Supply Cable Events")] public UnityEvent ConnectCablesButtonPressed = new();

        public UnityEvent ShowCableQuiz = new();

        public UnityEvent ShowTerminateQuiz = new();

        public UnityEvent TerminateCablesButtonPressed = new();

        // Quiz Flags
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

        // UI Elements
        private Button terminateCablesBtn;
        private Button connectCablesBtn;

        // Identifiers
        private const string ConnectCablesToBoxName = "BtnConnectCablesToBoxes";
        private const string TerminateCablesInBoxName = "BtnTerminateCables";

        protected override void ConfigureWorkflowButtons()
        {
            connectCablesBtn = Root.Q<Button>(ConnectCablesToBoxName);
            connectCablesBtn.clicked += HandleShowCableQuizEvent;
            SetConnectCablesBtnState(true);

            terminateCablesBtn = Root.Q<Button>(TerminateCablesInBoxName);
            terminateCablesBtn.clicked += HandleShowTerminateQuizEvent;
            SetTerminateCablesBtnState(false);
        }

        /// <summary>
        ///     Updates the task completion status label for the Supply Cables to Boxes button.
        ///     This method is invoked by <see cref="TaskHandler.OnCableMounted" />
        /// </summary>
        /// <param name="tasksCompleted">The number of completed tasks.</param>
        public void UpdateSupplyToBoxesCompleteTasksNum(int tasksCompleted)
        {
            SetButtonCompletedTaskCount(connectCablesBtn, tasksCompleted, SupplyCableToBoxesTotalTasks);
        }

        /// <summary>
        ///     Updates the task completion status label for the Terminate Cables in Box button.
        /// </summary>
        /// <param name="tasksCompleted">The number of completed tasks.</param>
        public void UpdateTerminateCompleteTasksNum(int tasksCompleted)
        {
            SetButtonCompletedTaskCount(terminateCablesBtn, tasksCompleted, TerminateCableTotalTasks);
        }

        // Set Button States

        public void SetConnectCablesBtnState(bool state)
        {
            connectCablesBtn.SetEnabled(state);
        }

        public void SetTerminateCablesBtnState(bool state)
        {
            terminateCablesBtn.SetEnabled(state);
        }

        // Set Button Status

        public void SetConnectCablesBtnStatus(WorkflowStatus status)
        {
            SetButtonStatus(connectCablesBtn, status);
        }

        public void SetTerminateCablesBtnStatus(WorkflowStatus status)
        {
            SetButtonStatus(terminateCablesBtn, status);
        }

        /// <summary>
        ///     Handles the event when the Connect Cables to Box button is pressed and the Cable Quiz is complete
        /// </summary>
        private void HandleConnectCableButtonPressedEvent()
        {
            HandleWorkflowButtonClick(connectCablesBtn, ConnectCablesButtonPressed);
        }

        /// <summary>
        ///     Handles the event when the Connect Cables to Box button is pressed and the Cable Quiz is incomplete
        /// </summary>
        private void HandleShowCableQuizEvent()
        {
            HandleWorkflowButtonClick(connectCablesBtn, ShowCableQuiz);
        }

        /// <summary>
        ///     Handles the event when the Terminate Cables in Box button is pressed and the Terminate Quiz is incomplete
        /// </summary>
        private void HandleShowTerminateQuizEvent()
        {
            HandleWorkflowButtonClick(terminateCablesBtn, ShowTerminateQuiz);
        }

        /// <summary>
        ///     Handles the event when the Terminate Cables in Box button is pressed and the Terminate Quiz is complete
        /// </summary>
        private void HandleTerminateCablesButtonPressedEvent()
        {
            HandleWorkflowButtonClick(terminateCablesBtn, TerminateCablesButtonPressed);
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
            Button button = Root.Q<Button>(buttonName);

            // Given that the `clicked` Action works with delegates, we need to remove the reference to the old 
            // functionality and add a reference to the new one
            button.clicked -= newFunctionality; // Ensure that there is no duplicate functionality
            button.clicked -= oldFunctionality;
            button.clicked += newFunctionality;
        }
    }
}