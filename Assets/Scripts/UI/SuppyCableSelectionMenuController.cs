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
        [field: SerializeField] public UnityEvent<MountableName> RouteSelected { get; private set; } = new();
        [field: SerializeField] public UnityEvent<Task> TaskSelected {  get; private set; } = new();
        [field: SerializeField] public UnityEvent<ConfirmSelectionInfo> ConfirmInfoChanged { get; private set; } = new();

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
        private VisualElement wiresContainer;
        private VisualElement cableRoutesContainer;
        private VisualElement backButtonContainer;
        private VisualElement toastMessage;
        private Button correctCable;

        private Task currentTask = Task.None;

        private const string CloseButtonName = "BtnClose";
        private const string BackButtonContainerName = "BackBtnContainer";

        private const string WiresContainerName = "WireToSelect";
        private const string CableRoutesContainerName = "CableRoutesToSelect";

        private const string RunSupplyCableName = "Run Supply Cable";
        private const string SelectSupplyCableName = "Select Supply Cable";
        private const string CableRoutesMainName = "BodyCableRoutes";
        private const string ToastMessageName = "ToastInvalidSelection";
        private const string CorrectCableName = "Btn142Romex";

        private readonly HashSet<Task> completedTasks = new();
        private readonly Dictionary<string, Task> tabOptionsDict = new();
        private readonly Dictionary<Task, VisualElement> tabContainers = new();
        private readonly Dictionary<string, TemplateContainer> bodySubMenus = new();

        private TemplateContainer currentSubMenu = null;

        private bool isRunSupplyCableMenuEnabled = true;

        private readonly Color LightOrange = new(1.0f, 0.753f, 0.035f);
        private readonly Color LightGrey = new(0.4150943f, 0.4150943f, 0.4150943f);
        private readonly Color DarkGrey = new(0.1764706f, 0.1764706f, 0.1764706f);
        private readonly Color TextGrey = new(0.70196f, 0.70196f, 0.70196f);
        private readonly Color red = new(0.69f, 0.0f, 0.125f,0.45f);

        private void Start()
        {
            // Initialize the UI elements and hide the menu during start
            InitUI();
            DisplayMenu(false);
        }

        public void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            MenuInitialized?.Invoke(rootContainer);
            window = rootContainer.Q<VisualElement>("Window");

            wiresContainer = rootContainer.Q<VisualElement>(WiresContainerName);
            cableRoutesContainer = rootContainer.Q<VisualElement>(CableRoutesContainerName);

            // Setup each sub menu
            rootContainer.Query<TemplateContainer>(className: "sub").ForEach(subMenu =>
            {
                bodySubMenus.Add(subMenu.name, subMenu);

                // Hide each sub menu initially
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

            // Item option buttons
            rootContainer.Query<Button>(className: "item-option").ForEach((button) =>
            {
                RegisterCommonItemButtonCallbacks(button);
                correctCable = rootContainer.Query<Button>(CorrectCableName);
                
                button.clicked += () =>
                {
                    if (button == correctCable)
                    {
                        toastMessage.style.visibility = Visibility.Hidden;
                        ToggleBackContainerLabel(backLabel);
                        ToggleCurrentMenu();
                    }
                    else
                    {
                        toastMessage.style.visibility = Visibility.Visible;
                        button.style.backgroundColor = red;
                        StartCoroutine("CloseMessageAfterSeconds");
                    }
                };
            });

            // Supply cable route buttons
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

            // Tab option buttons
            rootContainer.Query<Button>(className: "tab-button").ForEach((button) =>
            {
                // TODO remove the conditionals if doing all tabs implement.
                // This is here so to prevent buttons not done yet to not be clicked
                // Placeholder: Only assign functionality to Fan Box to Gang Box task and HomeRun To GangBox
                if (button.name == "BtnFanBoxToGangBox" || button.name == "BtnHomeRunToGangBox" || button.name == "BtnOutletBoxToGangBox")
                {
                    // Placeholder: DO nothing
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
                }
                
            });

            toastMessage = rootContainer.Query<VisualElement>(ToastMessageName);
            toastMessage.style.visibility = Visibility.Hidden;

            // TODO 
            // Placeholder: Only enable Fan Box to Gang Box tab
            //OnlyEnableSelectedTab(Task.ConnectFanBoxToGangBox);
            //OnlyEnableSelectedTab(Task.ConnectHomeRunToGangBox);
            //OnlyEnableSelectedTab(Task.ConnectOutletBoxToGangBox);
        }

        public void DisplayMenu(bool display)
        {
            HideSubMenus();
            if (display)
            {
                MenuOpened?.Invoke();
                rootContainer.style.display = DisplayStyle.Flex;
                window.style.display = DisplayStyle.Flex;
                backButtonContainer.style.display = DisplayStyle.Flex;
                EnablePendingTaskTabs();

                HandleTabClick(Task.ConnectFanBoxToGangBox, "FanBoxToGangBox");
                //HandleTabClick(Task.ConnectHomeRunToGangBox, "HomeRunToGangBox");
                //HandleTabClick(Task.ConnectOutletBoxToGangBox, "OutletBoxToGangBox");

            }
            else
            {
                MenuClosed?.Invoke();
                rootContainer.style.display = DisplayStyle.None;
                window.style.display = DisplayStyle.None;
                backButtonContainer.style.display  = DisplayStyle.None;
                wiresContainer.style.display = DisplayStyle.None;
                cableRoutesContainer.style.display = DisplayStyle.None;
                currentTask = Task.None;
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

            // Simulate clicking the tab again
            string buttonType = TaskToButtonType(task);
            DisplayMenu(true);
            HandleTabClick(task, buttonType);

            // Ensure that specific elements are invisible/disabled to only allow
            // the learner to reselect the route for the current task
            backButtonContainer.style.display = DisplayStyle.None;
            OnlyEnableSelectedTab(task);

            // Given that the initial state of the SupplyCableSelectionMenu is the
            // 'Run Supply Cable' Menu, we need to change the state manually.
            Label backLabel = backButtonContainer.Q<Label>();
            ToggleBackContainerLabel(backLabel);
            ToggleCurrentMenu();
        }

        public ConfirmSelectionInfo GetConfirmSelectionInfo(MountableName mountable, Task task)
        {
            string currentTaskString = ItemSelectionMenuController.GetEnumDescription(task);
            string mountableNameString = ItemSelectionMenuController.GetEnumDescription(mountable);

            // Only take the route option from the mountable name (example: 'A' from FanToGangA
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

        private void EnablePendingTaskTabs()
        {
            foreach (var kvp in tabContainers)
            {
                Task task = kvp.Key;

                if (!completedTasks.Contains(task))
                {
                    VisualElement tab = kvp.Value;
                    tab.SetEnabled(true);
                }
            }
        }

        private string TaskToButtonType(Task task)
        {
            string description = ItemSelectionMenuController.GetEnumDescription(task);
            
            // The `DescriptionAttribute` of a Task is expected as 'First Box & Second Box'
            // The expected button type is 'FirstBoxToSecondBox'. 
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
                UIHelper.UpdateBorderColor(button, LightOrange);
            });

            button.RegisterCallback<MouseOutEvent>((evt) =>
            {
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
                completedTasks.Add(currentTask);
                DisplayMenu(false);
            }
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

                // Toggle the Tab UI (current Tab OFF and new one ON)
                ToggleTabUI(newTask);

                // Set the Wires Container to visible
                wiresContainer.style.display = DisplayStyle.Flex;

                // Add tab-button click functionality depending on the current task
                TaskSelected?.Invoke(newTask);

                string subMenuName = CableRoutesMainName + buttonType;
                OpenSubMenu(bodySubMenus[subMenuName]);
            }
        }

        private void HandleBackButtonClick(Label label)
        {
            // If the "Run Supply Cable" menu is currently enabled
            if (isRunSupplyCableMenuEnabled)
            {
                // Invoke the BackButtonPressed event
                BackButtonPressed?.Invoke();
                // Hide the menu
                DisplayMenu(false);
            }
            else
            {
                // Change the label text on the back container
                ToggleBackContainerLabel(label);
                // Toggle the currently displayed menu
                ToggleCurrentMenu();
            }
        }

        private void ToggleBackContainerLabel(Label label)
        {
            if (label.text.Equals(RunSupplyCableName))
            {
                // Set the label text to the "Select Supply Cable" name
                label.text = SelectSupplyCableName;
            }
            else
            {
                // Set the label text to the "Run Supply Cable" name
                label.text = RunSupplyCableName;
            }
        }

        private void ToggleCurrentMenu()
        {
            // If the "Select Supply Cable" menu is currently enabled
            if (isRunSupplyCableMenuEnabled)
            {
                // Hide the "Wires" container and show the "Cable Routes" container
                wiresContainer.style.display = DisplayStyle.None;
                cableRoutesContainer.style.display = DisplayStyle.Flex;
                // Open the current submenu
                OpenSubMenu(currentSubMenu);
            }
            else
            {
                // Show the "Wires" container and hide the "Cable Routes" container
                wiresContainer.style.display = DisplayStyle.Flex;
                cableRoutesContainer.style.display = DisplayStyle.None;
                // Hide any open submenus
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
            // Iterate through all the available tasks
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
            yield return new WaitForSeconds(3);
            toastMessage.style.visibility = Visibility.Hidden;
        }
    }
}