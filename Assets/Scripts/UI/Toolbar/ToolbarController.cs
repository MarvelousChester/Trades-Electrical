using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class ToolbarController : MenuController
    {
        // Style selector contants
        public const string ClassButton = "toolbar-button";
        public const string ClassTaskButton = "toolbar-task-button";
        public const string ClassTaskButtonSelected = ClassTaskButton + UIHelper.ClassSelectedSuffix;


        // Class ID constants
        public const string ToolbarId = "Toolbar";
        public const string ProjectsSpecsButtonId = "BtnProjectSpecs";
        public const string TaskListButtonId = "BtnTaskList";
        public const string SettingsButtonId = "BtnSettings";
        public const string HelpButtonId = "BtnHelp";


        [Header("Navigation Events")]
        public UnityEvent ProjectSpecsButtonPressed = new();

        public UnityEvent TaskListButtonPressed = new();

        public UnityEvent HelpButtonPressed = new();
        
        public UnityEvent TransitionScene = new();
        

        /// <summary> Event invoked when the "Settings" button is pressed </summary>
        public UnityEvent SettingsButtonPressed = new();


        // Private fields
        private Button taskListBtn;
        private Button projectSpecsBtn;

        private Button helpBtn;
        private Button settingsBtn;

        public override void Initialize()
        {
            projectSpecsBtn = GetTaskButton(Root, ProjectsSpecsButtonId, ProjectSpecsButtonPressed);

            taskListBtn = GetTaskButton(Root, TaskListButtonId, TaskListButtonPressed);

            // Configure utility toolbar buttons
            settingsBtn = Root.Q<Button>(SettingsButtonId);
            settingsBtn.clicked += () => SettingsButtonPressed?.Invoke();

            // Help button is disabled currently
            helpBtn = Root.Q<Button>(HelpButtonId);
            helpBtn.clicked += () => HelpButtonPressed?.Invoke();
            helpBtn.SetEnabled(false);
            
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

            if (id == TaskListButtonId)
            {
                button.clicked += TaskListBtnFunctionToTaskListsMenu;
            }
            else
            {
                button.clicked += () =>
                {
                    // Button is marked as selected when clicked
                    SetOptionSelected(button, true);
                    // A little hacky but the style option needs to be applied before the event is invoked, 

                    action?.Invoke();
                };
            }

            return button;
        }


        // This set of function calls can later be replaced with better stack-based UI management
        public void SetProjectSpecsButtonSelected(bool selected) => SetOptionSelected(projectSpecsBtn, selected);

        public void SetTaskListButtonSelected(bool selected) => SetOptionSelected(taskListBtn, selected);
        
        public void SwapTaskListButtonFunctionalityToTransitionDryWall(bool isTransition)
        {
            if (isTransition)
            {
                UIHelper.SwapButtonFunctionality(Root, taskListBtn.name, TaskListBtnFunctionToTaskListsMenu, 
                    TaskListBtnFunctionToTransition );
            }
            else
            {
                UIHelper.SwapButtonFunctionality(Root, taskListBtn.name, TaskListBtnFunctionToTransition, 
                    TaskListBtnFunctionToTaskListsMenu );
            }
        }
        
        private void TaskListBtnFunctionToTransition()
        {
            TransitionScene?.Invoke();
        }

        private void TaskListBtnFunctionToTaskListsMenu()
        {
            SetOptionSelected(taskListBtn, true);
            TaskListButtonPressed?.Invoke();
        }
        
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
            SetOptionSelected(taskListBtn, false);
            SetOptionSelected(projectSpecsBtn, false);
        }

        /// <summary>
        ///     Invoked by <see cref="TaskSelectionMenuController.MenuOpened"/>
        /// </summary>
        public void FocusOnTaskListBtn()
        {
            taskListBtn.SetEnabled(true);
            projectSpecsBtn.SetEnabled(true);
        }

        public void FocusOnProjectSpecs()
        {
            taskListBtn.SetEnabled(false);
            projectSpecsBtn.SetEnabled(true);
        }


        /// <summary>
        /// Invoked by <see cref="BoxMounter.OnMountConfirm"/>
        ///            <see cref="TaskSelectionMenuController.CloseButtonPressed"/>
        ///            <see cref="RunSupplyCableMenuController.CloseButtonPressed"/=>
        ///            <see cref="SupplyCableSelectionMenuController.RouteSelected"/> 
        ///            <see cref="SupplyCableSelectionMenuController.CloseButtonPressed"/>
        /// </summary>
        public void ResetFocus()
        {
            taskListBtn.SetEnabled(true);
            projectSpecsBtn.SetEnabled(true);
        }


        /// <summary>
        /// Invoked by<see cref="ConfirmSelectionMenuController.MenuOpened"/>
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
    }
}
