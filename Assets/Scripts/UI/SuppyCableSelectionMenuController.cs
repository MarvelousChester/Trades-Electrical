using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class SupplyCableSelectionMenuController : MonoBehaviour
    {
        // Unity Events
        [field: SerializeField] public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuClosed { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent BackButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent<ToastMessageType> openToast { get; private set; } = new();
        [field: SerializeField] public UnityEvent<ToastMessageType> closeToast { get; private set; } = new();
        [field: SerializeField] public UnityEvent<MountableName> RouteSelected { get; private set; } = new();
        [field: SerializeField] public UnityEvent<Task> TaskSelected { get; private set; } = new();
        [field: SerializeField] public UnityEvent<ConfirmSelectionInfo> ConfirmInfoChanged { get; private set; } = new();

        public Task DefaultTaskScreen
        {
            get => defaultTaskScreen;
            private set
            {
                if (value == Task.None)
                {
                    value = DefaultTabWhenAllTasksCompleted;
                }

                defaultTaskScreen = value;
            }
        }

        // Sprites for specific Buttons
        [SerializeField]
        private Sprite closeButtonBlack;
        [SerializeField]
        private Sprite closeButtonWhite;
        [SerializeField]
        private Sprite backButtonBlack;
        [SerializeField]
        private Sprite backButtonWhite;

        private VisualElement rootContainer;
        private VisualElement window;
        private VisualElement bodyMain;
        private VisualElement wiresContainer;
        private VisualElement cableRoutesContainer;
        private VisualElement backButtonContainer;
        private VisualElement toastMessage;
        private Button correctCableButton;

        private bool isRunSupplyCableMenuEnabled = true;
        private bool isCloseMessageCoroutineComplete = false;
        private bool hasDefaultTaskView = true;

        private const Task DefaultTabWhenAllTasksCompleted = Task.ConnectFanBoxToGangBox;
        private Task defaultTaskScreen = Task.ConnectFanBoxToGangBox;
        private Task currentTask = Task.None;
        private TemplateContainer currentSubMenu = null;

        private ToastMessageType msgTypeToast;

        private const string CloseButtonName = "BtnClose";
        private const string BackButtonContainerName = "BackBtnContainer";

        private const string WiresContainerName = "WireToSelect";
        private const string SelectionArrayName = "SelectionArray";
        private const string CableRoutesContainerName = "CableRoutesToSelect";
        private const string MainWindowName = "Window";
        private const string BodyMainName = "BodyMain";

        private const string RunSupplyCableName = "Run Supply Cable";
        private const string SelectSupplyCableName = "Select Supply Cable";
        private const string CableRoutesMainName = "BodyCableRoutes";
        private const string ToastMessageName = "ToastInvalidSelection";
        private const string CorrectCableName = "Btn142Romex";

        public List<Task> MountableUITabOrderLeftToRightList;
        private readonly Dictionary<string, Task> tabOptionsDict = new();
        private readonly Dictionary<Task, VisualElement> tabContainers = new();
        private readonly Dictionary<string, TemplateContainer> bodySubMenus = new();
        private readonly Dictionary<Task, MountableName> selectedOptionMap = new();
        private readonly Dictionary<Task, Button> selectedButtonMap = new();

        private readonly Color LightOrange = new(1.0f, 0.753f, 0.035f);
        private readonly Color LightGrey = new(0.4150943f, 0.4150943f, 0.4150943f);
        private readonly Color DarkGrey = new(0.1764706f, 0.1764706f, 0.1764706f);
        private readonly Color TextGrey = new(0.70196f, 0.70196f, 0.70196f);
        private readonly Color Red = new(0.69f, 0.0f, 0.125f, 0.45f);

        private const int HideToastMessageAfterSeconds = 3;

        private void Start()
        {
            InitUI();
            DisplayMenu(false);
            MountableUITabOrderLeftToRightList = SelectionUIHelper.GetTabOrderLeftToRight(bodyMain, "Connect");
        }

        public void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            MenuInitialized?.Invoke(rootContainer);
            window = rootContainer.Q<VisualElement>(MainWindowName);
            bodyMain = window.Q<VisualElement>(BodyMainName);

            wiresContainer = rootContainer.Q<VisualElement>(WiresContainerName);
            cableRoutesContainer = rootContainer.Q<VisualElement>(CableRoutesContainerName);

            // Setup each sub menu and ensure they are initially hidden
            rootContainer.Query<TemplateContainer>(className: "sub").ForEach(subMenu =>
            {
                bodySubMenus.Add(subMenu.name, subMenu);
                subMenu.style.display = DisplayStyle.None;
            });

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
            backButtonContainer = rootContainer.Q<VisualElement>(BackButtonContainerName);
            Button backButton = backButtonContainer.Q<Button>();
            Label backLabel = backButtonContainer.Q<Label>();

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
                HandleBackButtonClick(backLabel);
            };

            // Item option button events
            rootContainer.Query<Button>(className: "item-option").ForEach((button) =>
            {
                RegisterCommonItemButtonCallbacks(button);
                correctCableButton = rootContainer.Query<Button>(CorrectCableName);

                button.clicked += () =>
                {
                    if (button == correctCableButton)
                    {
                        closeToast?.Invoke(msgTypeToast);
                        ToggleBackContainerLabel(backLabel);
                        ToggleCurrentMenu();
                        OnlyEnableSelectedTab(currentTask);
                    }
                    else
                    {
                        msgTypeToast = ToastMessageType.Error;
                        ResetWiresContainerState();
                        openToast?.Invoke(msgTypeToast);
                        button.style.backgroundColor = Red;
                        StartCoroutine(nameof(CloseMessageAfterSeconds));
                    }
                };
            });

            // Supply cable route button events
            rootContainer.Query<Button>(className: "cable-route-button").ForEach((button) =>
            {
                RegisterCommonItemButtonCallbacks(button);

                button.clicked += () =>
                {
                    button.style.backgroundColor = DarkGrey;
                    UIHelper.UpdateBorderColor(button, LightOrange);
                    HandleRouteClick(button);
                };
            });

            // One-time: Populate Tab Option dictionary
            PopulateTabOptionDictionary();

            // Tab option button events
            rootContainer.Query<Button>(className: "tab-button").ForEach((button) =>
            {
                Task newTask = tabOptionsDict[button.name];

                // Split button name in the "Btn" + buttonType
                string buttonType = button.name[3..];

                // Set the tab name based on button type
                string tabName = buttonType + "Tab";

                // Fetch the current tab container and add it to the dictionary
                VisualElement currentTabContainer = rootContainer.Q<VisualElement>(tabName);
                tabContainers.Add(newTask, currentTabContainer);

                button.clicked += () =>
                {
                    HandleTabClick(newTask, buttonType);
                };
            });

            toastMessage = rootContainer.Query<VisualElement>(ToastMessageName);
            toastMessage.style.visibility = Visibility.Hidden;
        }

        /// <summary>
        /// Invoked by <see cref="RunSupplyCableController.ConnectCablesButtonPressed"/>
        /// </summary>
        public void DisplayMenu(bool display)
        {
            HideSubMenus();

            if (display)
            {
                MenuOpened?.Invoke();
                rootContainer.style.display = DisplayStyle.Flex;
                window.style.display = DisplayStyle.Flex;
                backButtonContainer.style.display = DisplayStyle.Flex;
                EnableTabs();

                if (hasDefaultTaskView)
                {
                    DisplayNextDefaultTab();
                }
            }
            else
            {
                MenuClosed?.Invoke();
                rootContainer.style.display = DisplayStyle.None;
                window.style.display = DisplayStyle.None;
                backButtonContainer.style.display = DisplayStyle.None;
                wiresContainer.style.display = DisplayStyle.None;
                cableRoutesContainer.style.display = DisplayStyle.None;
                ToggleTabUI(Task.None);
            }
        }

        /// <summary>
        /// Invoked by <see cref="CableMounter.openCableRouteSelection"/>
        /// </summary>
        public void DisplayMenu(Task task)
        {
            if (task == Task.None)
            {
                HideSubMenus();
                return;
            }

            hasDefaultTaskView = false;

            // Simulate clicking the tab again
            DisplayMenu(true);
            string buttonType = TaskToButtonType(task);
            HandleTabClick(task, buttonType);

            // Ensure that specific elements are invisible/disabled to only allow
            // the learner to reselect the route for the current task
            backButtonContainer.style.display = DisplayStyle.None;
            OnlyEnableSelectedTab(task);

            // Given that the initial state of the SupplyCableSelectionMenu is the
            // 'Run Supply Cable' Menu, we need to change the state manually
            Label backLabel = backButtonContainer.Q<Label>();
            ToggleBackContainerLabel(backLabel);
            ToggleCurrentMenu();

            hasDefaultTaskView = true;
        }

        public void DisplayNextDefaultTab()
        {
            string buttonType = TaskToButtonType(DefaultTaskScreen);
            HandleTabClick(DefaultTaskScreen, buttonType);
        }

        /// Invoked by <see cref="TaskHandler.OnCableMounted"/>
        /// <param name="task">the new default task tab</param>
        public void SetNewDefaultTaskTab(Task task)
        {
            DefaultTaskScreen = task;
        }

        private ConfirmSelectionInfo GetConfirmSelectionInfo(MountableName mountable, Task task)
        {
            string currentTaskString = UIHelper.ToDescription(task);
            string mountableNameString = UIHelper.ToDescription(mountable);

            // Only take the route option from the mountable name (example: 'A' from FanToGangA)
            int lastIndex = mountableNameString.Length - 1;
            char currentRoute = mountableNameString[lastIndex];

            string mainLabelText = $"OPTION {currentRoute}";
            string secondaryLabelText = $"Preview Supply Cable ~ {currentTaskString}";

            return new ConfirmSelectionInfo()
            {
                MainLabelText = mainLabelText,
                SecondaryLabelText = secondaryLabelText,
                IsPreviewing = true
            };
        }

        private void EnableTabs()
        {
            foreach (var kvp in tabContainers)
            {
                VisualElement tab = kvp.Value;
                tab.SetEnabled(true);
            }
        }

        private string TaskToButtonType(Task task)
        {
            string description = UIHelper.ToDescription(task);

            // The 'DescriptionAttribute' of a Task is expected as 'First Box & Second Box',
            // whereas the expected button type is 'FirstBoxToSecondBox'
            return description.Replace(" ", string.Empty)
                              .Replace("&", "To");
        }

        private void OnlyEnableSelectedTab(Task taskToEnable)
        {
            foreach (var kvp in tabContainers)
            {
                if (kvp.Key != taskToEnable)
                {
                    kvp.Value.SetEnabled(false);
                }
            }
        }

        private void RegisterCommonItemButtonCallbacks(Button button)
        {
            button.RegisterCallback<MouseDownEvent>((evt) =>
            {
                button.style.backgroundColor = LightGrey;
                UIHelper.UpdateBorderColor(button, Color.white);
            }, TrickleDown.TrickleDown);

            button.RegisterCallback<MouseOverEvent>((evt) =>
            {
                if (selectedButtonMap.TryGetValue(currentTask, out Button selectedButton))
                {
                    // Skip highlighting on mouse hover if the button is the selected option
                    if (selectedButton == button) { return; }
                }
                UIHelper.UpdateBorderColor(button, LightOrange);
            });

            button.RegisterCallback<MouseOutEvent>((evt) =>
            {
                if (selectedButtonMap.TryGetValue(currentTask, out Button selectedButton))
                {
                    // Skip highlighting on mouse hover if the button is the selected option
                    if (selectedButton == button) { return; }
                }
                UIHelper.UpdateBorderColor(button, Color.black);
            });
        }

        private void HandleRouteClick(Button buttonClicked)
        {
            // Split button name as "Btn" + buttonType
            string buttonType = buttonClicked.name[3..];

            if (Enum.TryParse(buttonType, out MountableName route))
            {
                // Change the Confirm Selection Menu information beforehand
                ConfirmSelectionInfo cfi = GetConfirmSelectionInfo(route, currentTask);
                ConfirmInfoChanged?.Invoke(cfi);

                RouteSelected?.Invoke(route);
                selectedOptionMap[currentTask] = route;
                selectedButtonMap[currentTask] = buttonClicked;
                DisplayMenu(false);
            }
        }

        private void HighlightSelectedOption(Task task, VisualElement cableRouteContainer)
        {
            VisualElement selectedLabels = rootContainer.Q<VisualElement>("SelectedLabelArray");
            selectedLabels.Query<Label>().ForEach((label) =>
            {
                // Check if the selection option previously mapped to a task and if that's the case,
                // compare the last character of "Selected" Label UI element and the selected route.
                if (selectedOptionMap.TryGetValue(task, out MountableName route) &&
                    label.name[^1] == route.ToString()[^1])
                {
                    label.style.visibility = new StyleEnum<Visibility>(Visibility.Visible);
                }
                else
                {
                    label.style.visibility = new StyleEnum<Visibility>(Visibility.Hidden);
                }
            });

            cableRouteContainer.Query<Button>(className: "cable-route-button").ForEach(button =>
            {
                if (selectedButtonMap.TryGetValue(task, out Button selectedButton) &&
                    button == selectedButton)
                {
                    UIHelper.UpdateBorderColor(button, Color.white);
                }
                else
                {
                    UIHelper.UpdateBorderColor(button, Color.black);
                }
            });
        }

        private void HandleTabClick(Task newTask, string buttonType)
        {
            // Only handle a Tab Click Event when a different tab is clicked
            if (newTask != currentTask)
            {
                // Ensure that the flag is set to the correct state:
                // Reopening the menu after selecting a cable route will cause
                // incorrect values
                isRunSupplyCableMenuEnabled = true;

                ToggleTabUI(newTask);
                ShowWiresContainer();
                TaskSelected?.Invoke(newTask);

                string subMenuName = CableRoutesMainName + buttonType;
                OpenSubMenu(bodySubMenus[subMenuName]);
            }
        }

        private void ResetWiresContainerState()
        {
            VisualElement selectionArray = wiresContainer.Q<VisualElement>(SelectionArrayName);
            List<Button> selectionButtons = selectionArray.Query<Button>().ToList();

            foreach (var button in selectionButtons)
            {
                button.style.backgroundColor = DarkGrey;
                UIHelper.UpdateBorderColor(button, Color.black);
            }

            StopCloseMessageCoroutine();
        }

        private void ShowWiresContainer()
        {
            wiresContainer.style.display = DisplayStyle.Flex;
            cableRoutesContainer.style.display = DisplayStyle.None;
            ResetWiresContainerState();
        }

        private void ShowCableRoutesContainer()
        {
            wiresContainer.style.display = DisplayStyle.None;
            cableRoutesContainer.style.display = DisplayStyle.Flex;
        }

        private void HandleBackButtonClick(Label label)
        {
            if (isRunSupplyCableMenuEnabled)
            {
                BackButtonPressed?.Invoke();
                DisplayMenu(false);
            }
            else
            {
                ToggleBackContainerLabel(label);
                ToggleCurrentMenu();
                EnableTabs();
            }
        }

        private void ToggleBackContainerLabel(Label label)
        {
            if (label.text.Equals(RunSupplyCableName))
            {
                label.text = SelectSupplyCableName;
            }
            else
            {
                label.text = RunSupplyCableName;
            }
        }

        private void ToggleCurrentMenu()
        {
            if (isRunSupplyCableMenuEnabled)
            {
                ShowCableRoutesContainer();
                OpenSubMenu(currentSubMenu);
            }
            else
            {
                ShowWiresContainer();
                HideSubMenus();
            }

            // Flip the flag to toggle the current menu state
            isRunSupplyCableMenuEnabled = !isRunSupplyCableMenuEnabled;
        }

        private void OpenSubMenu(TemplateContainer subMenu)
        {
            subMenu.style.display = DisplayStyle.Flex;

            // Only turn the current sub menu invisible when a different sub-menu is requested to be opened
            if (currentSubMenu != null && !currentSubMenu.Equals(subMenu))
            {
                currentSubMenu.style.display = DisplayStyle.None;
            }

            currentSubMenu = subMenu;

            HighlightSelectedOption(currentTask, subMenu);
        }

        private void HideSubMenus()
        {
            foreach (TemplateContainer subMenuBody in bodySubMenus.Values)
            {
                subMenuBody.style.display = DisplayStyle.None;
            }
        }

        private void PopulateTabOptionDictionary()
        {
            foreach (Task task in Enum.GetValues(typeof(Task)))
            {
                string taskName = task.ToString();

                // Ignore any tasks that are not cable-related
                if (taskName.StartsWith("Connect"))
                {
                    // Translate a cable task to a button name and add it to the dictionary for future use
                    string btnName = taskName.Replace("Connect", "Btn");
                    tabOptionsDict.Add(btnName, task);
                }
            }
        }

        private void ToggleTabUI(Task newTask)
        {
            // Only trigger the toggle if there has been a task assigned previously
            if (currentTask != Task.None)
            {
                HighlightTab(false, currentTask);
            }

            HighlightTab(true, newTask);
            currentTask = newTask;
        }

        private void HighlightTab(bool shouldHighlight, Task task)
        {
            if (task == Task.None) { return; }

            Button button = tabContainers[task].Q<Button>();
            VisualElement highlightLine = tabContainers[task].Q<VisualElement>("HighlightLine");
            if (shouldHighlight)
            {
                // Modify the style of the button and highlight line to show its the selected tab
                button.style.color = LightOrange;
                highlightLine.style.display = DisplayStyle.Flex;
            }
            else
            {
                // Toggle the current tab off in the UI
                button.style.color = TextGrey;
                highlightLine.style.display = DisplayStyle.None;
            }
        }

        IEnumerator CloseMessageAfterSeconds()
        {
            yield return new WaitForSeconds(HideToastMessageAfterSeconds);
            closeToast?.Invoke(msgTypeToast);
            isCloseMessageCoroutineComplete = true;
        }

        private void StopCloseMessageCoroutine()
        {
            StopCoroutine(nameof(CloseMessageAfterSeconds));

            if (!isCloseMessageCoroutineComplete)
            {
                closeToast?.Invoke(msgTypeToast);
            }

            isCloseMessageCoroutineComplete = false;
        }
    }
}