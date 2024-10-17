using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class TerminateGangBoxSubMenu : MenuController
    {
        private const string AvailableLabelName = "LabelStatusAvailable";
        private const string NotAvailableLabelName = "LabelStatusNotAvailable";
        private const string CompleteLabelName = "LabelStatusComplete";
        
        public UnityEvent CloseButtonPressed = new();
        public UnityEvent BackButtonPressed = new();
        public UnityEvent<Task> TerminateTaskSelected = new();
        
        private VisualElement rootContainer;
        private VisualElement backButtonContainer;

        private readonly Dictionary<string, Task> itemOptionToTaskMap = new();
        private readonly Dictionary<Button, Dictionary<string, Label>> optionButtonToLabelsMap = new();

        private Task currentSubTask;

        public override void Initialize()
        {
            InitUI();
            Display(false);
        }

        /// <summary>
        ///     Initializes the user interface elements of the menu.
        /// </summary>
        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;

            // Close button events
            var closeButton = rootContainer.Q<Button>(UIHelper.CloseButtonId);
            closeButton.clicked += () =>
            {
                CloseButtonPressed.Invoke();
                Closed.Invoke();
                Display(false);
            };
            
            // Back button events
            backButtonContainer = rootContainer.Q<VisualElement>(UIHelper.BackButtonId);
            var backButton = backButtonContainer.Q<Button>();

            backButton.clicked += () =>
            {
                BackButtonPressed?.Invoke();
                Display(false);
            };

            // One-time setup
            PopulateItemOptionToTaskMap();

            // Categorized option buttons events
            rootContainer.Query<Button>(className: "item-option").ForEach((button) =>
            {
                PopulateCurrentLabelsMapping(button);
                OnlyEnableOptionButtonLabel(button, AvailableLabelName);
                
                // TODO Enable when wires added
                button.SetEnabled(false);
                OnlyEnableOptionButtonLabel(button, AvailableLabelName);
                
                
                button.clicked += () =>
                {
                    currentSubTask = itemOptionToTaskMap[button.name];
                    TerminateTaskSelected?.Invoke(currentSubTask);
                    Display(false);
                };
            });
        }

        
        /// <summary>
        ///     Handles the event when all wires in a box are terminated
        /// </summary>
        /// <param name="mountingTask">The mounting task that is being processed</param>
        public void HandleAllWiresTerminated(Task task)
        {
            if (task == Task.None) return;
            currentSubTask = task;

            // Fetch the current button mapping the task name to its associated button
            var buttonName = Array.Find(itemOptionToTaskMap.Keys.ToArray(),
                button => itemOptionToTaskMap[button] == currentSubTask);
            var button = rootContainer.Q<Button>(className: "item-option", name: buttonName);

            // Mark mounting task as completed
            OnlyEnableOptionButtonLabel(button, CompleteLabelName);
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
            var availableLabel = button.Q<Label>(AvailableLabelName);
            var notAvailableLabel = button.Q<Label>(NotAvailableLabelName);
            var completeLabel = button.Q<Label>(CompleteLabelName);

            var currentLabelsMap = new Dictionary<string, Label>
            {
                { AvailableLabelName, availableLabel },
                { NotAvailableLabelName, notAvailableLabel },
                { CompleteLabelName, completeLabel }
            };

            optionButtonToLabelsMap.Add(button, currentLabelsMap);
        }
        

        /// <summary>
        ///     Populates the itemOptionToTaskMap with button name to terminate task
        ///     mappings
        /// </summary>
        private void PopulateItemOptionToTaskMap()
        {
            foreach (Task task in Enum.GetValues(typeof(Task)))
            {
                var taskName = task.ToString();

                if (!taskName.StartsWith("TerminateGang") && taskName.EndsWith("Box")) continue;

                // Translate a terminate task to a button name and add it to the itemOptionMap
                var btnName = taskName.Replace("TerminateGang", "Btn");
                itemOptionToTaskMap.Add(btnName, task);
            }
        }
    }
}