using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;


namespace VARLab.TradesElectrical
{

    /// <summary>
    ///     Tracks all <see cref="MenuController"/> objects related to the Task List workflow
    ///     so that it can treat the Task Selection Menu and all of its relevant sub-menus
    ///     as related.
    ///     
    ///     When opening or closing the Task List from the Toolbar, top-level Task List menu or
    ///     a relevant sub-menu is displayed, based on the current game context.
    ///     
    ///     Currently, only the main task menus (Box Mounting, Run Supply Cables, Device Selection)
    ///     are considered for context-based display. This could be expanded further to handle
    ///     the "Supply Cable Selection", "Terminate Cables in Boxes", and even "Terminate Gang Box Sub-Menu"
    ///     but for simplicity these sub-menus are not considered for auto-navigation yet.
    /// </summary>
    public class TaskMenuRouter : MonoBehaviour
    {
        [Header("Systems")]
        public TaskHandler TaskHandler;

        [Header("Menu Controllers")]
        public MenuController TaskSelectionMenu;            // Top-level task menu
        public MenuController BoxMountingSelectionMenu;     // Tabbed selection menu for boxes
        public MenuController RunSupplyCableMenu;           // Task selection menu for cables
        public MenuController SupplyCableSelectionMenu;     // Tabbed selection menu for running cables
        public MenuController TerminateCablesMenu;          // Selection menu for terminating cables
        public MenuController TerminateGangBoxSubMenu;      // Sub-menu specifically for gang box cables
        public MenuController DeviceSelectionMenu;          // Tabbed selection menu for devices

        [Header("Quiz Controllers")]
        public MenuController RunCablesQuizMenu;
        public MenuController TerminateCablesQuizMenu;

        [Header("Dialogs")]
        public MenuController SceneTransitionDialog;
        public MenuController FinalSceneTransitionDialog;

        [Header("Events")]
        public UnityEvent Opened;
        public UnityEvent Closed;
        
        // Private fields
        private HashSet<MenuController> taskMenuElements = null;
        private bool showMainMenu = true;


        // Properties
        public MenuController MenuContext { get; set; }

        /// <summary>
        ///     Uses LINQ to determine if any of the Task List menus are currently displayed
        /// </summary>
        public bool IsTaskMenuDisplayed => taskMenuElements.Any(menu => menu.IsOpen);


        /// <remarks>
        ///     During testing, it was uncovered that there is a potential race condition in
        ///     this code if this Start() callback is executed before the Start() callbacks
        ///     of the various MenuControllers referenced (particularly the SceneTransitionDialog).
        ///     
        ///     Due to the order of Start() methods in children before parents, this will likely 
        ///     not be an issue, though the potential for issue is noted here.
        /// </remarks>
        protected void Start()
        {
            InitializeMenuCollection();
            InitializeEvents();
        }

        // UI Controls
        public void InitializeMenuCollection()
        {
            // SceneTransitionDialog is specifically ignored from this list
            taskMenuElements = new()
            {
                // Adding all standard menu controllers
                TaskSelectionMenu,
                BoxMountingSelectionMenu,
                SupplyCableSelectionMenu,
                RunSupplyCableMenu,
                TerminateCablesMenu,
                TerminateGangBoxSubMenu,

                // Adding Quiz Menus 
                RunCablesQuizMenu,
                TerminateCablesQuizMenu
            };
        }

        /// <summary>
        ///     Defines the relevant menu context based on events triggered mainly through the
        ///     <see cref="TaskHandler"/> (as it drives the main sim workflow)
        /// </summary>
        public void InitializeEvents()
        {
            // Since Box Mounting is the first task, that menu is the default, but the
            // top-level menu should be shown until the task is "In Progress"
            MenuContext = BoxMountingSelectionMenu;
            OverrideMenuContext(true);


            // Once Box Mounting tasks are completed, the Run Supply Cable menu is the default,
            // but the top-level menu should be shown until the task is "In Progress"
            TaskHandler.BoxMountingTasksCorrect?.AddListener(() =>
            {
                MenuContext = RunSupplyCableMenu;
                OverrideMenuContext(true);
            });

            // Once all Supply Cable tasks are completed, the Scene Transition Dialog
            // should be shown.
            TaskHandler.RunSupplyCablesTaskCorrect?.AddListener(() =>
            {
                MenuContext = SceneTransitionDialog;
                // Ensure that the SceneTransitionDialog IS shown, instead of the top-level menu
                OverrideMenuContext(false); 
            });

            // After the scene transitions, the Device Selection menu is the default task menu,
            // but the top-level menu should be shown until the task is "In Progress"
            SceneTransitionDialog.Closed?.AddListener(() =>
            {
                MenuContext = DeviceSelectionMenu;
                OverrideMenuContext(true);
            });
            
            // After the scene transitions, the Task Selection menu is the default
            FinalSceneTransitionDialog.Closed?.AddListener(() =>
            {
                MenuContext = TaskSelectionMenu;
                OverrideMenuContext(true);
            });

            // Once a specific task menu is opened and a task is marked as "In Progress",
            // the "Task Menu" button will open directly to that specific menu.
            BoxMountingSelectionMenu.Opened?.AddListener(() => OverrideMenuContext(false));
            RunSupplyCableMenu.Opened?.AddListener(() => OverrideMenuContext(false));
            DeviceSelectionMenu.Opened?.AddListener(() => OverrideMenuContext(false));
        }

        public void OverrideMenuContext(bool value)
        {
            showMainMenu = value;
        }


        public void ToggleRelevantTaskMenu()
        {
            // Closes any/all menus if there is a menu shown currently
            if (IsTaskMenuDisplayed)
            {
                CloseAllTaskMenus();
                return;
            }

            OpenRelevantTaskMenu();
        }

        public void OpenRelevantTaskMenu()
        {
            // Ensures two task menus are not opened at the same time due to change of context.
            // This will be made redundant by changes from TE-544
            if (IsTaskMenuDisplayed) { return; }

            // Opens the relevant task menu based on the current game state and context
            if (showMainMenu)
            {
                TaskSelectionMenu.Open();
            }
            else
            {
                MenuContext.Open();
            }

            Opened?.Invoke();
        }

        public void CloseAllTaskMenus()
        {
            if (taskMenuElements == null) { return; }

            foreach (var menu in taskMenuElements)
            {
                menu.Close();
            }

            Closed?.Invoke();
        }
    }
}