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
        private const string BackButtonContainerName = "BackBtnLabel";
        private const string CloseButtonName = "BtnClose";

        private const string AvailableLabelName = "LabelStatusAvailable";
        private const string NotAvailableLabelName = "LabelStatusNotAvailable";
        private const string CompleteLabelName = "LabelStatusComplete";

        [field: SerializeField] public UnityEvent MenuOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuClosed { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent BackButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent<Task> TerminateTaskSelected { get; private set; } = new();

        [field: SerializeField] public UnityEvent<Task> TerminateGangBoxSubTaskSelected { get; private set; } = new();

        private VisualElement rootContainer;
        private VisualElement backButtonContainer;

        private readonly Dictionary<string, Task> ItemOptionToTaskMap = new();
        private readonly Dictionary<Button, Dictionary<string, Label>> OptionButtonToLabelsMap = new();
        private readonly List<Task> GangBoxSubTasks = new();

        private Task currentTask;
        private const Task FallbackGangBoxTask = Task.TerminateGangBox;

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

            // Close button events
            var closeButton = rootContainer.Q<Button>(CloseButtonName);

            closeButton.clicked += () =>
            {
                CloseButtonPressed?.Invoke();
                DisplayMenu(false);
            };

            // Back button events
            backButtonContainer = rootContainer.Q<VisualElement>(BackButtonContainerName);
            var backButton = backButtonContainer.Q<Button>();

            backButton.clicked += () =>
            {
                BackButtonPressed?.Invoke();
                DisplayMenu(false);
            };

            // One-time setup
            PopulateItemOptionToTaskMap();

            // Categorized option buttons events
            rootContainer.Query<Button>(className: "item-option").ForEach((button) =>
            {
                PopulateCurrentLabelsMapping(button);
                OnlyEnableOptionButtonLabel(button, AvailableLabelName);

                if (button.name == "BtnGangBox")
                {
                    button.clicked += () =>
                    {
                        currentTask = ItemOptionToTaskMap[button.name];
                        TerminateGangBoxSubTaskSelected?.Invoke(currentTask);
                        DisplayMenu(false);
                    };
                }
                else
                {
                    button.clicked += () =>
                    {
                        currentTask = ItemOptionToTaskMap[button.name];
                        TerminateTaskSelected?.Invoke(currentTask);
                        DisplayMenu(false);
                    };
                }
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
        ///     Handles the event when all wires in a box are terminated (excluding Gang Box)
        /// </summary>
        /// <param name="mountingTask">The mounting task that is being processed</param>
        public void HandleAllWiresTerminated(WireMountingTask mountingTask)
        {
            if (mountingTask.TaskName == Task.None) return;
            if (GangBoxSubTasks.Contains(mountingTask.TaskName)) return;

            currentTask = mountingTask.TaskName;
            Button button = GetButtonFromValidTask(currentTask);

            // Mark mounting task as completed
            OnlyEnableOptionButtonLabel(button, CompleteLabelName);
        }

        public void SetTerminateTaskBtnEnabled(Task mountingTask, bool status)
        {
            if (mountingTask == Task.None) return;
            currentTask = mountingTask;
            Button button = GetButtonFromValidTask(currentTask);

            // Mark mounting task as completed
            button.SetEnabled(false);
        }

        /// <summary>
        ///     Handles the event when all wires in the gang box have been terminated
        /// </summary>
        /// <param name="subTask">The subtask that invoked the functionality</param>
        public void HandleAllGangBoxWiresTerminated(Task subTask)
        {
            if (subTask == Task.None) return;
            if (!GangBoxSubTasks.Contains(subTask)) return;

            currentTask = FallbackGangBoxTask;
            Button button = GetButtonFromValidTask(currentTask);

            // Mark gang box task as completed
            OnlyEnableOptionButtonLabel(button, CompleteLabelName);
        }

        /// <summary>
        ///     Retrieves the current button mapping the task name to its associated button
        /// </summary>
        /// <param name="task">The task associated with the button to retrieve</param>
        /// <returns>A button object representing the option button</returns>
        private Button GetButtonFromValidTask(Task task)
        {
            var buttonName = Array.Find(ItemOptionToTaskMap.Keys.ToArray(),
                button => ItemOptionToTaskMap[button] == task);

            return rootContainer.Q<Button>(name: buttonName);
        }

        /// <summary>
        ///     Displays specified label on the given button by hiding all other labels and displaying the target.
        /// </summary>
        /// <param name="button">The button whose label needs to be displayed.</param>
        /// <param name="labelName">The name of the label to be displayed.</param>
        private void OnlyEnableOptionButtonLabel(Button button, string labelName)
        {
            HideAllCurrentOptionLabels(button);
            OptionButtonToLabelsMap[button][labelName].style.display = DisplayStyle.Flex;
        }

        /// <summary>
        ///     Hides all the option labels associated with the specified button.
        ///     This method is used to ensure that only the relevant label is displayed for the button.
        /// </summary>
        /// <param name="button">The button whose option labels need to be hidden.</param>
        private void HideAllCurrentOptionLabels(Button button)
        {
            foreach (var label in OptionButtonToLabelsMap[button].Select(kvp => kvp.Value))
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
            var availableLabel = button.Q<Label>(AvailableLabelName);
            var notAvailableLabel = button.Q<Label>(NotAvailableLabelName);
            var completeLabel = button.Q<Label>(CompleteLabelName);

            var currentLabelsMap = new Dictionary<string, Label>
            {
                { AvailableLabelName, availableLabel },
                { NotAvailableLabelName, notAvailableLabel },
                { CompleteLabelName, completeLabel }
            };

            OptionButtonToLabelsMap.Add(button, currentLabelsMap);
        }

        /// <summary>
        ///     Populates the ItemOptionToTaskMap with button name to terminate task
        ///     mappings
        /// </summary>
        private void PopulateItemOptionToTaskMap()
        {
            foreach (Task task in Enum.GetValues(typeof(Task)))
            {
                var taskName = task.ToString();

                // Ignore any tasks that are not terminate-related
                if (!taskName.StartsWith("Terminate")) continue;
                if (!taskName.EndsWith("Box"))
                {
                    GangBoxSubTasks.Add(task);
                    continue;
                }

                // Translate a terminate task to a button name and add it to the itemOptionMap
                var btnName = taskName.Replace("Terminate", "Btn");
                ItemOptionToTaskMap.Add(btnName, task);
            }
        }
    }
}