using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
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

        private void Start()
        {
            InitUI();
            DisplayMenu(false);
        }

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
                OnlyEnableOptionButtonLabel(button, TaskCountLabelName);

                // PLACEHOLDER: Only terminating light box for this sprint
                // PLEASE REMOVE IN THE FUTURE
                if (button.name == "BtnLightBox")
                {
                    button.RegisterCallback<MouseDownEvent>((evt) =>
                    {
                        button.style.backgroundColor = lightGrey;
                        UIHelper.UpdateBorderColor(button, Color.white);
                    }, TrickleDown.TrickleDown);

                    button.RegisterCallback<MouseOverEvent>((evt) =>
                    {
                        UIHelper.UpdateBorderColor(button, lightOrange);
                    });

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
                }
                else
                {
                    // Placeholder
                    OnlyEnableOptionButtonLabel(button, NotAvailableLabelName);
                    button.SetEnabled(false);
                }
            });
        }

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

        public void OnSubTaskCompletion(Task taskName)
        {
            if (taskName == Task.None) return;
            currentTask = taskName;

            var buttonName = Array.Find(itemOptionToTaskMap.Keys.ToArray(),
                button => itemOptionToTaskMap[button] == currentTask);
            var button = rootContainer.Q<Button>(className: "item-option", name: buttonName);

            var currentCompletedSubTasksCount = ++completedSubTasksMap[currentTask];
            if (currentCompletedSubTasksCount == maxWireOptions)
            {
                OnlyEnableOptionButtonLabel(button, CompleteLabelName);
                button.SetEnabled(false); // to confirm
            }
            else
            {
                SetTaskCountLabelText(button, currentCompletedSubTasksCount);
            }
        }

        public static int GetMaxWireOptions()
        {
            return Enum.GetValues(typeof(WireOptions))
                .Cast<WireOptions>()
                .Count(option => option != WireOptions.None);
        }

        private void SetTaskCountLabelText(Button button, int currentCompletedSubTasks)
        {
            optionButtonToLabelsMap[button][TaskCountLabelName].text =
                $"{currentCompletedSubTasks} of {maxWireOptions} complete";
        }

        private void OnlyEnableOptionButtonLabel(Button button, string labelName)
        {
            HideAllCurrentOptionLabels(button);
            optionButtonToLabelsMap[button][labelName].style.display = DisplayStyle.Flex;
        }

        private void HideAllCurrentOptionLabels(Button button)
        {
            foreach (var label in optionButtonToLabelsMap[button].Select(kvp => kvp.Value))
            {
                label.style.display = DisplayStyle.None;
            }
        }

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