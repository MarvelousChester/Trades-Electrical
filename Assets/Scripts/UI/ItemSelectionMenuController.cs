using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class ItemSelectionMenuController : MonoBehaviour
    {
        [SerializeField]
        private TaskHandler taskHandler;

        [SerializeField]
        private Sprite backButtonBlack;
        [SerializeField]
        private Sprite backButtonWhite;

        [SerializeField]
        private Sprite closeButtonBlack;
        [SerializeField]
        private Sprite closeButtonWhite;

        [field: SerializeField]
        public UnityEvent<MountableType> ItemSelected { get; private set; } = new();

        [SerializeField]
        private UnityEvent menuOpened = new();
        public UnityEvent MenuOpened { get => menuOpened; }

        [SerializeField]
        private UnityEvent menuClosed = new();
        public UnityEvent MenuClosed { get => menuClosed; }

        [SerializeField]
        private UnityEvent closeButtonPressed = new();
        public UnityEvent CloseButtonPressed { get => closeButtonPressed; }

        private VisualElement rootContainer;
        private VisualElement bodyMain;
        private TemplateContainer currentSubMenu = null;

        private VisualElement backButtonContainer;

        private readonly Color LightOrange = new(1.0f, 0.753f, 0.035f);
        private readonly Color LightGrey = new(0.4150943f, 0.4150943f, 0.4150943f);
        private readonly Color DarkGrey = new(0.1764706f, 0.1764706f, 0.1764706f);
        private readonly Color transparent = new(0, 0, 0, 0);
        private readonly Color TextGrey = new(0.70196f, 0.70196f, 0.70196f);
        private const string BackButtonName = "BtnBack";
        private const string CloseButtonName = "BtnClose";

        private Dictionary<string, Task> tabOptionsDict = new();
        private readonly Dictionary<string, TemplateContainer> bodySubMenus = new();

        private Task currentTask = Task.None;
        
        private void Start()
        {
            InitUI();
            DisplayMenu(false);
        }

        public void DisplayMenu(bool display)
        {
            if (display)
            {
                menuOpened?.Invoke();
            }
            else
            {
                menuClosed?.Invoke();
                currentTask = Task.None;
            }

            rootContainer.style.display = display ? DisplayStyle.Flex : DisplayStyle.None;
            bodyMain.style.display = DisplayStyle.Flex ;
            HideSubMenus();
        }

        public void DisplayMenu(Task task)
        {
            DisplayMenu(true);
            currentTask = task;
        }

        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            bodyMain = rootContainer.Q<VisualElement>("BodyMain");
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
                closeButtonPressed?.Invoke();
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

            backButton.clicked += () => GoBack();

            backButtonContainer = rootContainer.Q<VisualElement>("BackBtnContainer");
            backButtonContainer.style.display = DisplayStyle.Flex;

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
                    HandleButtonClick(button.name);
                };
            });

            // Populate tabButton dictionary to be used to assign functionality
            PopulateTabOptionDictionary();

            // Categorized tab-button events
            rootContainer.Query<Button>(className: "tab-button").ForEach((button) =>
            {
                // Fetch the current task based on the button clicked
                Task currentTabTask = tabOptionsDict[button.name];

                // Split button name in the Item Selection Menu.uxml as "Btn" + buttonType
                string buttonType = button.name[3..];

                // Construct the label name to query based on button type
                string labelName = buttonType + "TabLabel";

                Debug.Log($"labelName: {labelName}");

                Label tabLabel = rootContainer.Q<Label>(labelName);

                // Add tab-button click functionality depending on the current task
                button.clicked += () =>
                {
                    resetButtons();
                    taskHandler.OnMountingTaskClick(Convert.ToInt32(currentTabTask));
                    HandleButtonClick("BtnSubBoxes");

                    // Modify the style of the button and label to show its the selected menu
                    button.style.borderBottomColor = LightOrange;
                    button.style.borderBottomWidth = new StyleFloat(9);
                    tabLabel.style.color = LightOrange; 
                };
            });
        }

        private void resetButtons()
        {

            rootContainer.Query<Button>(className: "tab-button").ForEach((button) =>
            {
                // Split button name in the Item Selection Menu.uxml as "Btn" + buttonType
                string buttonType = button.name[3..];

                // Construct the label name to query based on button type
                string labelName = buttonType + "TabLabel";

                Debug.Log($"labelName: {labelName}");

                Label tabLabel = rootContainer.Q<Label>(labelName);
                button.style.borderBottomColor = transparent;
                tabLabel.style.color = TextGrey;
            });
        }
        private void HandleButtonClick(string buttonName)
        {
            // Split button name in the Item Selection Menu.uxml as "Btn" + buttonType
            string buttonType = buttonName[3..];
            if (Enum.TryParse(buttonType, out MountableType item))
            {
                // Item/equipment option button clicked
                ItemSelected?.Invoke(item);
                DisplayMenu(false);
            }
            else
            {
                // Item/equipment type button clicked
                // Construct the sub menu name by clicked button type and current task. This
                // enables the sub menu to only display appropriate options for the current task.
                string subMenuName = "Body" + buttonType + currentTask;
                OpenSubMenu(bodySubMenus[subMenuName]);
            }
        }

        private void OpenSubMenu(TemplateContainer subMenu)
        {
            //bodyMain.style.display = DisplayStyle.None;
            subMenu.style.display = DisplayStyle.Flex;
            backButtonContainer.style.display = DisplayStyle.Flex;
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

        private void GoBack()
        {
            currentSubMenu.style.display = DisplayStyle.None;
            currentSubMenu = null;
            backButtonContainer.style.display = DisplayStyle.None;
            bodyMain.style.display = DisplayStyle.Flex;
        }

        /// <summary>
        /// Helper method to populate the tab option dictionaries based on the known Task(s)
        /// </summary>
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
    }
}
