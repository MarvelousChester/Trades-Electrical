using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UIElements;
using Cursor = UnityEngine.UIElements.Cursor;

namespace VARLab.TradesElectrical
{ 
    public class ItemSelectionMenuController : MonoBehaviour
    {
        [SerializeField]
        private Sprite backButtonBlack;
        [SerializeField]
        private Sprite backButtonWhite;

        [SerializeField]
        private Sprite closeButtonBlack;
        [SerializeField]
        private Sprite closeButtonWhite;

        [SerializeField]
        private Texture2D blockedCursorTexture;

        [field: SerializeField]
        public UnityEvent<MountableName> ItemSelected { get; private set; } = new();
        [SerializeField] private TaskHandler taskHandler;
        [field: SerializeField]
        public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();
        [SerializeField]
        private UnityEvent menuOpened = new();
        public UnityEvent MenuOpened { get => menuOpened; }

        [SerializeField]
        private UnityEvent menuClosed = new();
        public UnityEvent MenuClosed { get => menuClosed; }

        [FormerlySerializedAs("closeButtonPressed")]
        [SerializeField]
        private UnityEvent menuDiscarded = new();
        public UnityEvent MenuDiscarded { get => menuDiscarded; }


        [field: SerializeField] public UnityEvent BackButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseButtonPressed { get; private set; } = new();

        [field: SerializeField] public UnityEvent<Task> TaskSelected { get; private set; } = new();
        [field: SerializeField] public UnityEvent<ConfirmSelectionInfo> ConfirmInfoChanged { get; private set; } = new();
        [field: SerializeField] public UnityEvent<Dictionary<MountableName, string>> SetMountableButtonTextMap { get; private set; } = new();

        private Cursor blockedCursor;

        private VisualElement rootContainer;
        private VisualElement bodyMain;
        private TemplateContainer currentSubMenu = null;

        private VisualElement backButtonContainer;

        private readonly Color LightOrange = new(1.0f, 0.753f, 0.035f);
        private readonly Color LightGrey = new(0.4150943f, 0.4150943f, 0.4150943f);
        private readonly Color DarkGrey = new(0.1764706f, 0.1764706f, 0.1764706f);
        private readonly Color TextGrey = new(0.70196f, 0.70196f, 0.70196f);

        private const string BackButtonName = "BtnBack";
        private const string CloseButtonName = "BtnClose";
        private const string mountedItemText = "Box installed";
        private readonly Dictionary<Task, VisualElement> buttonTabPairs = new();
        private readonly Dictionary<Task, Button> itemsSelectedDict = new();

        private readonly Dictionary<string, Task> tabOptionsDict = new();
        private readonly Dictionary<string, TemplateContainer> bodySubMenus = new();
        private readonly HashSet<Task> completedTasks = new();
        private readonly Dictionary<Task, List<Button>> disableableItemOptionsDict = new();
        private readonly Dictionary<Task, HashSet<Button>> taskItemOptions = new();
        public List<Task> MountableUITabOrderLeftToRightList;
        private Task currentTask = Task.None;
        private Task defaultTaskScreen = Task.MountFanBox;
        private bool defaultTaskTabViewSet = true;

        private void Start()
        {
            InitUI();
            DisplayMenu(false);
            PopulateDictionaryWithDisableableItems();
            PopulateDictionaryWithTaskItemsOptions();
            MountableUITabOrderLeftToRightList = SelectionUIHelper.GetTabOrderLeftToRight(bodyMain, "Mount");
        }

        public void DisplayMenu(bool display)
        {
            if (display)
            {
                menuOpened?.Invoke(); // Create event in task handler that will determine the task to be on
                rootContainer.style.display = DisplayStyle.Flex;
                bodyMain.style.display = DisplayStyle.Flex;
                backButtonContainer.style.display = DisplayStyle.Flex;
                EnablePendingTaskTabs();

                if (defaultTaskTabViewSet)
                {
                    DisplayMenuWithDefaultTaskTab(defaultTaskScreen);
                }
            }
            else
            {
                menuClosed?.Invoke();
                HighlightTab(false, currentTask);
                currentTask = Task.None;
                rootContainer.style.display = DisplayStyle.None;
                bodyMain.style.display = DisplayStyle.None;
                backButtonContainer.style.display = DisplayStyle.None;
            }
        }

        public void DisplayMenu(Task task)
        {
            if (task == Task.None)
            {
                HideSubMenus();
                return;
            }
            defaultTaskTabViewSet = false;

            DisplayMenu(true);
            backButtonContainer.style.display = DisplayStyle.None;
            // Toggle the UI (new tab ON and the current OFF)
            ToggleTabUI(task);
            // Add tab-button click functionality depending on the current task
            TaskSelected?.Invoke(task);

            HandleButtonClick("BtnSubBoxes");
            OnlyEnableSelectedTab(task);
            defaultTaskTabViewSet = true;
        }

        private void DisplayMenuWithDefaultTaskTab(Task task)
        {
            if (task == Task.None)
            {
                HideSubMenus();
                return;
            }
            ToggleTabUI(task);
            HandleButtonClick("BtnSubBoxes");
            TaskSelected?.Invoke(task);
        }

        /// Invoked by <see cref="TaskHandler.OnEquipmentMounted"/>
        /// <param name="task"></param>
        public void SetNewDefaultTaskTab(Task task)
        {
            defaultTaskScreen = task;
        }

        private void OnlyEnableSelectedTab(Task taskToEnable)
        {
            foreach (var kvp in buttonTabPairs)
            {
                if (kvp.Key != taskToEnable)
                {
                    kvp.Value.SetEnabled(false);
                }
            }
        }

        private void EnablePendingTaskTabs()
        {
            foreach (var kvp in buttonTabPairs)
            {
                Task task = kvp.Key;
                VisualElement tab = kvp.Value;
                tab.SetEnabled(true);
            }
        }

        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            bodyMain = rootContainer.Q<VisualElement>("BodyMain");
            MenuInitialized?.Invoke(rootContainer);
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
                DiscardMenu();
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
                DiscardMenu();
            };

            backButtonContainer = rootContainer.Q<VisualElement>("BackBtnContainer");
            backButtonContainer.style.display = DisplayStyle.Flex;

            // One-time setup: Button Text Map
            Dictionary<MountableName, string> buttonTextMap = new();

            // Categorized option buttons events
            rootContainer.Query<Button>(className: "item-option").ForEach((button) =>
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
                    button.style.backgroundColor = DarkGrey;
                    UIHelper.UpdateBorderColor(button, Color.black);
                });

                button.clicked += () =>
                {
                    button.style.backgroundColor = DarkGrey;
                    UIHelper.UpdateBorderColor(button, LightOrange);
                    HandleButtonClick(button);
                };

                // Add each friendly mapping to the buttonTextMap

                // Split button name in the Item Selection Menu.uxml as "Btn" + buttonType
                string buttonType = button.name[3..];
                if (Enum.TryParse(buttonType, out MountableName item))
                {
                    if (!buttonTextMap.ContainsKey(item))
                    {
                        buttonTextMap.Add(item, button.text);
                    }
                }
            });

            // One-time setup: Transmit the buttonTextMap
            SetMountableButtonTextMap?.Invoke(buttonTextMap);

            // One-time setup: Blocked Cursor
            blockedCursor = new Cursor()
            {
                hotspot = new Vector2(16, 16),
                texture = blockedCursorTexture
            };

            // Populate tabButton dictionary to be used to assign functionality
            PopulateTabOptionDictionary();

            // Categorized tab-button events
            rootContainer.Query<Button>(className: "tab-button").ForEach((button) =>
            {
                // Fetch the current task based on the button clicked
                Task tabTask = tabOptionsDict[button.name];

                // Split button name in the Item Selection Menu.uxml as "Btn" + buttonType
                string buttonType = button.name[3..];

                // Construct the label object to query based on button type
                string tabName = buttonType + "Tab";
                VisualElement tab = rootContainer.Q<VisualElement>(tabName);

                // Add the current button-label pair
                buttonTabPairs.Add(tabTask, tab);

                button.clicked += () =>
                {
                    Task newTask = tabOptionsDict[button.name];

                    // Toggle the UI (new tab ON and the current OFF)
                    ToggleTabUI(newTask);

                    // Add tab-button click functionality depending on the current task
                    TaskSelected?.Invoke(newTask);

                    string subMenuName = "BodySubBoxes" + newTask;
                    OpenSubMenu(bodySubMenus[subMenuName]);
                };
            });
        }

        /// <summary>
        /// Purpose: To get item menu options that are not correct so those can be disabled to limit options
        /// </summary>
        private void PopulateDictionaryWithDisableableItems()
        {
            BoxMountingTask[] tasks =
                FindObjectsByType<BoxMountingTask>(FindObjectsInactive.Exclude, FindObjectsSortMode.InstanceID);
            foreach (var task in tasks)
            {
                string subMenuName = "BodySubBoxes" + task.TaskName;
                List<Button> canDisableButtons = new List<Button>();

                if (!bodySubMenus.TryGetValue((subMenuName), out TemplateContainer subMenu))
                {
                    Debug.Log($"Unable to find sub menu named: {subMenuName}");
                    continue;
                }

                subMenu.Query<Button>(className: "item-option").ForEach(button =>
                {
                    Enum.TryParse(button.name[3..], out MountableName mountable);
                    if (mountable != task.CorrectMountable)
                    {
                        canDisableButtons.Add(button);
                    }
                });
                disableableItemOptionsDict.Add(task.TaskName, canDisableButtons);
            }
        }
        
        private void PopulateDictionaryWithTaskItemsOptions()
        {
            BoxMountingTask[] tasks =
                FindObjectsByType<BoxMountingTask>(FindObjectsInactive.Exclude, FindObjectsSortMode.InstanceID);
            foreach (var task in tasks)
            {
                string subMenuName = "BodySubBoxes" + task.TaskName;
                HashSet<Button> itemOptions  = new HashSet<Button>();

                if (!bodySubMenus.TryGetValue((subMenuName), out TemplateContainer subMenu))
                {
                    Debug.Log($"Unable to find sub menu named: {subMenuName}");
                    continue;
                }
                subMenu.Query<Button>(className: "item-option").ForEach(button =>
                {
                    Enum.TryParse(button.name[3..], out MountableName mountable);
                    itemOptions.Add(button);
                });
                taskItemOptions.Add(task.TaskName, itemOptions);
            }
        }
        
        public void DisableAllTaskOptions(Task task)
        {
            // For Each Btn Option In Task, Disable Buttons for tab
            foreach (Button btn in taskItemOptions[task])
            {
                SetItemButtonCursor(btn, blockedCursor);
                btn.SetEnabled(false);
            }
            disableableItemOptionsDict.Clear();
        }
        
        public void DisableSelectedOption(Task task)
        {
            itemsSelectedDict[task].SetEnabled(false);
            SetItemButtonCursor(itemsSelectedDict[task], blockedCursor);
        }
        
        public void DisableTaskOption(Task task, MountableName name)
        {
            string btnName = "Btn" + name;
            string subMenuName = "BodySubBoxes" + task;
            Button buttonToSearch = bodySubMenus[subMenuName].Q<Button>(btnName);
            Button buttonToDisable;
            taskItemOptions[task].TryGetValue(buttonToSearch, out buttonToDisable);
            buttonToDisable.SetEnabled(false);
            SetItemButtonCursor(buttonToDisable, blockedCursor);
        }

        public void EnableOnlySelectedOption(Task task)
        {
            // For Each Btn Option In Task, Disable Buttons for tab
            foreach (Button btn in taskItemOptions[task])
            {
                if (btn == itemsSelectedDict[task])
                { continue; }
                SetItemButtonCursor(btn, blockedCursor);
                btn.SetEnabled(false);
            }
            disableableItemOptionsDict.Clear();
        }
        
        public void EnableSelectedOption(Task task)
        {
            itemsSelectedDict[task].SetEnabled(true);
            SetItemButtonCursor(itemsSelectedDict[task], new Cursor());
        }
        
        private void PopulateListWithTabOrderLeftToRight()
        {
            int UNDERLINE_ELEMENT = 1;
            foreach (var element in bodyMain.Q<VisualElement>("Tabs").Children().Skip(UNDERLINE_ELEMENT))
            {
                string elementName = "Mount" + element.name.Substring(0, element.name.Length - 3);
                Enum.TryParse(elementName, out Task type);
                MountableUITabOrderLeftToRightList.Add(type);
            }
        }

        private void DiscardMenu()
        {
            menuDiscarded?.Invoke();
            DisplayMenu(false);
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

            Button button = buttonTabPairs[task].Q<Button>();
            VisualElement highlightLine = buttonTabPairs[task].Q<VisualElement>("HighlightLine");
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

        /// <summary>
        /// Button click Handler with a concrete button as param 
        /// </summary>
        /// <param name="buttonClicked">the button clicked</param>
        private void HandleButtonClick(Button buttonClicked)
        {
            // Split button name in the Item Selection Menu.uxml as "Btn" + buttonType
            string buttonType = buttonClicked.name[3..];
            if (Enum.TryParse(buttonType, out MountableName item))
            {
                string buttonText = buttonClicked.text;

                // Change the Confirm Selection Menu information beforehand
                ConfirmSelectionInfo cfi = GetConfirmSelectionInfo(buttonText, currentTask);
                ConfirmInfoChanged?.Invoke(cfi);
            
                // Item/equipment option button clicked
                ItemSelected?.Invoke(item);
                buttonTabPairs[currentTask].Q<VisualElement>("CheckMark").style.display = DisplayStyle.Flex;
                
                if (itemsSelectedDict.ContainsKey(currentTask))
                {
                    Debug.Log("New Task Selected, UI To Default");
                    Button previousButtonClickForTask = itemsSelectedDict[currentTask];
                    UpdateBtnToDefault(previousButtonClickForTask);
                }
                UpdateBtnToMountedStatus(buttonClicked);
                completedTasks.Add(currentTask);
                itemsSelectedDict[currentTask] = buttonClicked;
                DisplayMenu(false);
            }
        }
        
        private void UpdateBtnToMountedStatus(Button button)
        {
            UIHelper.UpdateBorderColor(button, Color.white);
            VisualElement parent = button.parent;
            Label btnLabel = parent.Q<Label>("BtnLabel");
            btnLabel.style.display = DisplayStyle.Flex;
            btnLabel.text = mountedItemText;
            button.RegisterCallback<MouseOutEvent>((evt) =>
            {
                button.style.backgroundColor = DarkGrey;
                UIHelper.UpdateBorderColor(button,  Color.white);
            });
        }

        private void UpdateBtnToDefault(Button button)
        {
            UIHelper.UpdateBorderColor(button, Color.black);
            VisualElement parent = button.parent;
            Label btnLabel = parent.Q<Label>("BtnLabel");
            btnLabel.text = string.Empty;
            btnLabel.style.display = DisplayStyle.None;
            button.RegisterCallback<MouseOutEvent>((evt) =>
            {
                button.style.backgroundColor = DarkGrey;
                UIHelper.UpdateBorderColor(button,  Color.black);
            });
        }
        
        
        /// <summary>
        /// Button click Handler with a string name (concrete button is not necessary)
        /// </summary>
        /// <param name="buttonName">the name of the button clicked</param>
        private void HandleButtonClick(string buttonName)
        {
            // Split button name in the Item Selection Menu.uxml as "Btn" + buttonType
            string buttonType = buttonName[3..];

            // Item/equipment type button clicked
            // Construct the sub menu name by clicked button type and current task. This
            // enables the sub menu to only display appropriate options for the current task.
            string subMenuName = "Body" + buttonType + currentTask;
            OpenSubMenu(bodySubMenus[subMenuName]);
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
            currentSubMenu = null;

        }

        private void PopulateTabOptionDictionary()
        {
            // Iterate through all the available tasks
            foreach (Task task in Enum.GetValues(typeof(Task)))
            {
                // Translate a mount task to a button name and add it to the dictionary for future use
                string btnName = task.ToString().Replace("Mount", "Btn");
                tabOptionsDict.Add(btnName, task);
            }
        }
        
        private void HandleItemSelectedUIForBlock(Button itemBtn)
        {
            // Disable the item selected
            itemBtn.SetEnabled(false);

            // Set the cursor to blocked
            SetItemButtonCursor(itemBtn, blockedCursor);

            // Enable the previous item for this task and reset its cursor
            if (itemsSelectedDict.ContainsKey(currentTask))
            {
                itemsSelectedDict[currentTask].SetEnabled(true);
                SetItemButtonCursor(itemsSelectedDict[currentTask], new Cursor());
            }
            itemsSelectedDict[currentTask] = itemBtn;
        }

        private void SetItemButtonCursor(Button itemBtn, Cursor cursor)
        {
            StyleCursor newStyleCursor = new(cursor);
            itemBtn.style.cursor = newStyleCursor;
            itemBtn.Q<VisualElement>("ButtonImage").style.cursor = newStyleCursor;
        }

        public static ConfirmSelectionInfo GetConfirmSelectionInfo(string mountableText, Task task)
        {
            string currentTaskString = UIHelper.ToDescription(task);

            string mainLabelText = $"Is this location confirmed for {mountableText}?";
            string secondaryLabelText = $"Install {currentTaskString}";

            return new ConfirmSelectionInfo()
            {
                MainLabelText = mainLabelText,
                SecondaryLabelText = secondaryLabelText,
                IsPreviewing = false
            };
        }
    }
}
