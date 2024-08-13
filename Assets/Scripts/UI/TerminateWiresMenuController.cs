using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    /// <summary>
    ///     This class is a MonoBehaviour that manages the UI and behaviour of the TerminateWiresMenu in our
    ///     simulation.
    /// </summary>
    public class TerminateWiresMenuController : MonoBehaviour
    {
        [field: SerializeField] public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuClosed { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent BackButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent<Task> TerminateTaskSelected { get; private set; } = new();

        [SerializeField] private Sprite closeButtonBlack;
        [SerializeField] private Sprite closeButtonWhite;
        [SerializeField] private Sprite backButtonBlack;
        [SerializeField] private Sprite backButtonWhite;

        private readonly Color lightOrange = new(1.0f, 0.753f, 0.035f);
        private readonly Color lightGrey = new(0.4150943f, 0.4150943f, 0.4150943f);
        private readonly Color darkGrey = new(0.1764706f, 0.1764706f, 0.1764706f);
        private readonly Color textGrey = new(0.70196f, 0.70196f, 0.70196f);

        private VisualElement rootContainer;
        private VisualElement backButtonContainer;

        private readonly Dictionary<string, Task> itemOptionToTaskMap = new();
        private readonly Dictionary<Task, int> completedSubTasksMap = new();
        private readonly Dictionary<Button, Dictionary<string, Label>> optionButtonToLabelsMap = new();

        private Task currentTask;

        private const string BackButtonContainerName = "BackBtnLabel";
        private const string CloseButtonName = "BtnClose";

        private const string TaskCountLabelName = "TaskCount";
        private const string NotAvailableLabelName = "LabelStatusNotAvailable";
        private const string CompleteLabelName = "LabelStatusComplete";

        private int maxWireOptions;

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
        ///     Initializes the user interface elements of the menu.
        /// </summary>
        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            MenuInitialized?.Invoke(rootContainer);

            // Close button events
            var closeButton = rootContainer.Q<Button>(CloseButtonName);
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
            backButtonContainer = rootContainer.Q<VisualElement>(BackButtonContainerName);
            var backButton = backButtonContainer.Q<Button>();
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


            // One-time setup
            PopulateTerminateTasksMaps();
            maxWireOptions = GetMaxWireOptions();

            // Categorized option buttons events
            rootContainer.Query<Button>(className: "item-option").ForEach((button) =>
            {
                PopulateCurrentLabelsMapping(button);
                // Enable this line of code when the terminating options are available
                // OnlyEnableOptionButtonLabel(button, TaskCountLabelName);

                // Placeholder: No termination option is available
                OnlyEnableOptionButtonLabel(button, NotAvailableLabelName);
                button.SetEnabled(false);
                return;

                // FUTURE PLACEHOLDER: Only terminating light box for the future as a POC
                if (button.name != "BtnLightBox") return;

                button.RegisterCallback<MouseDownEvent>((evt) =>
                {
                    button.style.backgroundColor = lightGrey;
                    UIHelper.UpdateBorderColor(button, Color.white);
                }, TrickleDown.TrickleDown);

                button.RegisterCallback<MouseOverEvent>((evt) => { UIHelper.UpdateBorderColor(button, lightOrange); });

                button.RegisterCallback<MouseOutEvent>((evt) =>
                {
                    button.style.backgroundColor = darkGrey;
                    UIHelper.UpdateBorderColor(button, Color.black);
                });

                button.clicked += () =>
                {
                    currentTask = itemOptionToTaskMap[button.name];
                    TerminateTaskSelected?.Invoke(currentTask);
                    DisplayMenu(false);
                };
            });
        }

        /// <summary>
        ///     Displays or hides the menu based on the given visibility flag.
        /// </summary>
        /// <param name="isVisible">
        ///     A boolean value indicating whether the menu should be visible or hidden.
        /// </param>
        public void DisplayMenu(bool isVisible)
        {
            if (isVisible)
            {
                MenuOpened?.Invoke();

                rootContainer.style.display = DisplayStyle.Flex;
                backButtonContainer.style.display = DisplayStyle.Flex;
            }
            else
            {
                MenuClosed?.Invoke();

                rootContainer.style.display = DisplayStyle.None;
                backButtonContainer.style.display = DisplayStyle.None;
            }
        }

        /// <summary>
        ///     Handles the completion of a sub-task within the current task
        /// </summary>
        /// <param name="taskName">
        ///     The name of the completed sub-task.
        /// </param>
        public void OnSubTaskCompletion(Task taskName)
        {
            if (taskName == Task.None) return;
            currentTask = taskName;

            // Fetch the current button mapping the task name to its associated button
            var buttonName = Array.Find(itemOptionToTaskMap.Keys.ToArray(),
                button => itemOptionToTaskMap[button] == currentTask);
            var button = rootContainer.Q<Button>(className: "item-option", name: buttonName);

            // Determine and handle whether all subTasks have been completed or not
            var currentCompletedSubTasksCount = ++completedSubTasksMap[currentTask];
            if (currentCompletedSubTasksCount == maxWireOptions)
            {
                // TODO: Confirm what should be done when all sub tasks have been completed for a specific box
                OnlyEnableOptionButtonLabel(button, CompleteLabelName);
                button.SetEnabled(false);
            }
            else
            {
                SetTaskCountLabelText(button, currentCompletedSubTasksCount);
            }
        }

        /// <summary>
        ///     Calculates the maximum number of wire options, excluding the None option.
        /// </summary>
        /// <returns>The maximum number of wire options.</returns>
        public static int GetMaxWireOptions()
        {
            return Enum.GetValues(typeof(WireOptions))
                .Cast<WireOptions>()
                .Count(option => option != WireOptions.None);
        }

        /// <summary>
        ///     Updates the task count label on the specified button to display the current progress of
        ///     completed sub-tasks.
        /// </summary>
        /// <param name="button">The button whose task count label needs to be updated.</param>
        /// <param name="currentCompletedSubTasks">
        ///     The current number of completed sub-tasks for the associated
        ///     task.
        /// </param>
        private void SetTaskCountLabelText(Button button, int currentCompletedSubTasks)
        {
            optionButtonToLabelsMap[button][TaskCountLabelName].text =
                $"{currentCompletedSubTasks} of {maxWireOptions} complete";
        }

        /// <summary>
        ///     Displays specified label on the given button by hiding all other labels and displaying the target.
        /// </summary>
        /// <param name="button">The button whose label needs to be displayed.</param>
        /// <param name="labelName">The name of the label to be displayed.</param>
        private void OnlyEnableOptionButtonLabel(Button button, string labelName)
        {
            HideAllCurrentOptionLabels(button);
            optionButtonToLabelsMap[button][labelName].style.display = DisplayStyle.Flex;
        }

        /// <summary>
        ///     Hides all the option labels associated with the specified button.
        ///     This method is used to ensure that only the relevant label is displayed for the button.
        /// </summary>
        /// <param name="button">The button whose option labels need to be hidden.</param>
        private void HideAllCurrentOptionLabels(Button button)
        {
            foreach (var label in optionButtonToLabelsMap[button].Select(kvp => kvp.Value))
            {
                label.style.display = DisplayStyle.None;
            }
        }

        /// <summary>
        ///     Populates the mapping between the specified button and its associated labels.
        ///     This method is used to store references to the task count, not available, and complete labels
        ///     for the given button, so that they can be easily accessed and updated later.
        /// </summary>
        /// <param name="button">The button whose labels need to be mapped.</param>
        private void PopulateCurrentLabelsMapping(Button button)
        {
            var taskCountLabel = button.Q<Label>(TaskCountLabelName);
            var notAvailableLabel = button.Q<Label>(NotAvailableLabelName);
            var completeLabel = button.Q<Label>(CompleteLabelName);

            var currentLabelsMap = new Dictionary<string, Label>
            {
                { TaskCountLabelName, taskCountLabel },
                { NotAvailableLabelName, notAvailableLabel },
                { CompleteLabelName, completeLabel }
            };

            optionButtonToLabelsMap.Add(button, currentLabelsMap);
        }

        /// <summary>
        ///     Populates the maps that keep track of terminate-related tasks and their completion status.
        ///     This method currently handles the itemOptionToTaskMap and completedSubTasksMap.
        /// </summary>
        private void PopulateTerminateTasksMaps()
        {
            foreach (Task task in Enum.GetValues(typeof(Task)))
            {
                var taskName = task.ToString();

                // Ignore any tasks that are not terminate-related
                if (!taskName.StartsWith("Terminate")) continue;

                // Translate a terminate task to a button name and add it to the itemOptionMap
                var btnName = taskName.Replace("Terminate", "Btn");
                itemOptionToTaskMap.Add(btnName, task);

                // Initialize current key in completedSubTasksMap
                completedSubTasksMap.Add(task, 0);
            }
        }
    }
}