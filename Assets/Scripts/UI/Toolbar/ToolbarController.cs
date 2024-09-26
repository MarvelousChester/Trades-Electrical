using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    [RequireComponent(typeof(UIDocument))]
    public class ToolbarController : MonoBehaviour
    {
        // Style selector contants

        public const string ClassButton = "toolbar-button";

        public const string ClassTaskButton = "toolbar-task-button";

        public const string ClassTaskButtonSelected = ClassTaskButton + UIHelper.ClassSelectedSuffix;

        public const string ToolbarId = "Toolbar";

        public const string ClosedToolbarId = "ToolbarClosed";

        public const string OpenToolbarButtonId = "BtnOpenToolbar";

        public const string ClosedToolbarButtonId = "BtnHideToolbar";

        public const string ProjectsSpecsButtonId = "BtnProjectSpecs";

        public const string TaskListButtonId = "BtnTaskList";

        public const string InspectionResultsButtonId = "BtnInspectionResults";

        public const string SettingsButtonId = "BtnSettings";

        public const string HelpButtonId = "BtnHelp";


        [Header("Events")]
        public UnityEvent<VisualElement> Initialized = new();

        public UnityEvent Shown = new();

        public UnityEvent Hidden = new();

        public UnityEvent ProjectSpecsButtonPressed = new();

        public UnityEvent TaskListButtonPressed = new();

        public UnityEvent InspectionResultsButtonPressed = new();

        public UnityEvent HelpButtonPressed = new();
        
        /// <summary> Event invoked when the "Settings" button is pressed </summary>
        public UnityEvent SettingsButtonPressed = new();

        private VisualElement root;
        private VisualElement toolbar;
        private TemplateContainer closeTab;

        private List<VisualElement> optionButtons;

        private Button taskListBtn;
        private Button projectSpecsBtn;
        private Button inspectionResultsBtn;

        private Button helpBtn;
        private Button settingsBtn;
        
        private void Start()
        {
            InitUI();
            Show();
        }

        public void Show()
        {
            toolbar.style.display = DisplayStyle.Flex;
            closeTab.style.display = DisplayStyle.None;
            Shown?.Invoke();
        }

        public void Hide()
        {
            toolbar.style.display = DisplayStyle.None;
            closeTab.style.display = DisplayStyle.Flex;
            Hidden?.Invoke();
        }

        private void InitUI()
        {
            root = GetComponent<UIDocument>().rootVisualElement;
            closeTab = root.Q<TemplateContainer>(ClosedToolbarId);
            toolbar = root.Q<VisualElement>(ToolbarId);

            projectSpecsBtn = GetTaskButton(toolbar, ProjectsSpecsButtonId, ProjectSpecsButtonPressed);

            taskListBtn = GetTaskButton(toolbar, TaskListButtonId, TaskListButtonPressed);

            inspectionResultsBtn = GetTaskButton(toolbar, InspectionResultsButtonId, InspectionResultsButtonPressed);

            // Track all task buttons
            optionButtons = new() { projectSpecsBtn, taskListBtn, inspectionResultsBtn };

            // Why call this method to iterate over all buttons, and then query for the individual buttons later?
            //SetupOptionButtons(toolbar.Q<VisualElement>("OptionsBackground"));

            SetupToolbarNavigation();

            // Configure utility toolbar buttons
            settingsBtn = toolbar.Q<Button>(SettingsButtonId);
            settingsBtn.clicked += () => SettingsButtonPressed?.Invoke();

            // Help button is disabled currently
            helpBtn = toolbar.Q<Button>(HelpButtonId);
            helpBtn.clicked += () => HelpButtonPressed?.Invoke();
            helpBtn.SetEnabled(false);
            
            Initialized?.Invoke(root);
        }

        /// <summary>
        ///     Factory for the main buttons in the taskbar that open the key menus for the DLX
        /// </summary>
        /// <param name="root">Room element from which to query</param>
        /// <param name="id">Element id to query for</param>
        /// <param name="action">Callback to be executed when the button is clicked</param>
        /// <returns>
        ///     Button for the corresponding <paramref name="id"/> with the 
        ///     specified <paramref name="action"/> set on click
        /// </returns>
        private Button GetTaskButton(VisualElement root, string id, UnityEvent action)
        {
            Button button = root.Q<Button>(id);

            if (button == null)
            {
                Debug.LogError($"No Task button found for id '{id}'");
                return null;
            }

            // Ensures button is not selected on start
            SetOptionSelected(button, false);

            button.clicked += () =>
            {
                // Button is marked as selected when clicked
                SetOptionSelected(button, true);
                // A little hacky but the style option needs to be applied before the event is invoked, 

                action?.Invoke();
            };

            return button;
        }

        /// <summary>
        ///     Configures navigation buttons to show or hide the toolbar
        /// </summary>
        private void SetupToolbarNavigation()
        {
            // Toolbar navigation
            Button hideBtn = toolbar.Q<Button>(ClosedToolbarButtonId);
            hideBtn.clicked += Hide;

            Button showBtn = closeTab.Q<Button>(OpenToolbarButtonId);
            showBtn.clicked += Show;
        }

        // This set of function calls can later be replaced with better stack-based UI management
        public void SetProjectSpecsButtonSelected(bool selected) => SetOptionSelected(projectSpecsBtn, selected);

        public void SetTaskListButtonSelected(bool selected) => SetOptionSelected(taskListBtn, selected);

        public void SetInspectionResulsButtonSelected(bool selected) => SetOptionSelected(inspectionResultsBtn, selected);

        /// <summary>
        ///     Used to change the style of the task buttons in the toolbar when they are selected or deselected
        /// </summary>
        /// <param name="button"></param>
        /// <param name="selected"></param>
        private void SetOptionSelected(VisualElement button, bool selected)
        {
            if (button == null) { return; }

            if (selected)
            {
                button.AddToClassList(ClassTaskButtonSelected);
            }
            else
            {
                button.RemoveFromClassList(ClassTaskButtonSelected);
            }
        }

        public void ResetSelectedButton()
        {
            foreach (VisualElement element in optionButtons)
            {
                SetOptionSelected(element, false);
            }
        }

        /// <summary>
        ///     Invoked by <see cref="TaskSelectionMenuController.MenuOpened"/>
        /// </summary>
        public void FocusOnTaskListBtn()
        {
            taskListBtn.SetEnabled(true);
            projectSpecsBtn.SetEnabled(true);
            inspectionResultsBtn.SetEnabled(false);
        }

        public void FocusOnProjectSpecs()
        {
            taskListBtn.SetEnabled(false);
            projectSpecsBtn.SetEnabled(true);
            inspectionResultsBtn.SetEnabled(false);
        }

        /// <summary>
        ///     Invoked by <see cref="ProjectSpecificationMenuController.MenuOpened"/>
        /// </summary>
        public void FocusInspectionResults()
        {
            taskListBtn.SetEnabled(false);
            projectSpecsBtn.SetEnabled(false);
            inspectionResultsBtn.SetEnabled(true);
        }

        /// <summary>
        /// Invoked by <see cref="BoxMounter.OnMountConfirm"/>
        ///            <see cref="TaskSelectionMenuController.CloseButtonPressed"/>
        ///            <see cref="RunSupplyCableController.CloseButtonPressed"/=>
        ///            <see cref="SupplyCableSelectionMenuController.RouteSelected"/> 
        ///            <see cref="SupplyCableSelectionMenuController.CloseButtonPressed"/>
        /// </summary>
        public void ResetFocus(){
            taskListBtn.SetEnabled(true);
            projectSpecsBtn.SetEnabled(true);

            // TODO: Enable when integrating inspection results UI
            inspectionResultsBtn.SetEnabled(false);
        }


        /// <summary>
        /// Invoked by<see cref="ConfirmSelectionMenuController.MenuOpened"/>
        ///           <see cref="ConfirmSelectionMenuController.MenuClosed"/>
        ///           <see cref="ConfirmSelectionMenuController.MenuClosed"/>
        ///           <see cref="ConfirmSelectionMenuController.PreviewRedoButtonPressed"/>
        ///           <see cref="SupplyCableSelectionMenuController.MenuOpened"/>
        ///           <see cref="TaskHandler.PreviewingMountLocations"/>
        /// </summary>
        public void SetTaskListBtnOn(bool status)
        {
            taskListBtn.SetEnabled(status);
        }

        /// <see cref="SupplyCableSelectionMenuController.MenuOpened"/>
        public void SetProjectSpecsBtnOn(bool status)
        {
            projectSpecsBtn.SetEnabled(status);
        }

        /// <see cref="SupplyCableSelectionMenuController.MenuOpened"/>
        public void SetInspectionResultsBtnOn(bool status)
        {
            inspectionResultsBtn.SetEnabled(status);
        }
    }
}
