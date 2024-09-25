using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    [RequireComponent(typeof(UIDocument))]
    public class ToolbarUI : MonoBehaviour
    {
        // Evends need just be fields

        [field: SerializeField] public UnityEvent<VisualElement> ToolbarInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent ToolbarOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent ToolbarHidden { get; private set; } = new();
        [field: SerializeField] public UnityEvent ProjectSpecsBtnPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent TaskListBtnPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent InspectionResultsBtnPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent HelpBtnPressed { get; private set; } = new();
        
        /// <summary> Event invoked when the "Settings" button is pressed </summary>
        public UnityEvent SettingsButtonPressed = new();

        // This colour assignment will be set instead through pseudo-classes (:hover, :hover:active)
        private readonly Color amber = new(1.0f, 0.753f, 0.035f, 1.0f);
        private VisualElement toolbar;
        private TemplateContainer closeTab;
        private List<VisualElement> optionButtonArray;
        private Button taskListBtn;
        private Button projectSpecsBtn;
        private Button inspectionResultsBtn;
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
            ToolbarOpened?.Invoke();
        }

        public void Hide()
        {
            toolbar.style.display = DisplayStyle.None;
            closeTab.style.display = DisplayStyle.Flex;
            ToolbarHidden?.Invoke();
        }

        public void ResetSelectedButton()
        {
            foreach (VisualElement btnContainer in optionButtonArray)
            {
                VisualElement highlightBar = btnContainer.Q<VisualElement>("HighlightBar");
                highlightBar.style.display = DisplayStyle.None;
            }
        }

        private void InitUI()
        {
            VisualElement rootElement = GetComponent<UIDocument>().rootVisualElement;
            closeTab = rootElement.Q<TemplateContainer>("ToolbarClosed");
            toolbar = rootElement.Q<VisualElement>("Toolbar");

            // Why call this method to iterate over all buttons, and then query for the individual buttons later?
            SetupOptionButtons(toolbar.Q<VisualElement>("OptionsBackground"));

            Button hideBtn = toolbar.Q<Button>("BtnHideToolbar");
            hideBtn.clicked += Hide;

            Button showBtn = closeTab.Q<Button>("BtnOpenToolbar");
            showBtn.clicked += Show;
            
            taskListBtn = toolbar.Q<VisualElement>("TaskListBtnContainer").Q<Button>();
            projectSpecsBtn = toolbar.Q<VisualElement>("ProjectSpecsBtnContainer").Q<Button>();
            inspectionResultsBtn = toolbar.Q<VisualElement>("InspectionResultsBtnContainer").Q<Button>();
            
            // Configure settings menu
            settingsBtn = toolbar.Q<Button>("BtnSettings");
            
            ToolbarInitialized?.Invoke(rootElement);
        }

        // <summary>
        /// Invoked by <see cref="TaskSelectionMenuController.MenuOpened"/>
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
        // <summary>
        /// Invoked by <see cref="ProjectSpecificationsUIController.MenuOpened"/>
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
        
        
        
        private void SetupOptionButtons(VisualElement root)
        {
            // Querying for elements when I have specifically found all elements I could need in Init()? Why
            optionButtonArray = root.Query(className: "btn-container").ToList();    
            foreach (VisualElement btnContainer in optionButtonArray)
            {
                Button button = btnContainer.Q<Button>();
                VisualElement icon = button.Q<VisualElement>("Icon");
                Label label = button.Q<Label>("Label");
                VisualElement highlightBar = btnContainer.Q<VisualElement>("HighlightBar");
                highlightBar.style.display = DisplayStyle.None;

                switch (btnContainer.name)
                {
                    // And then a switch-case when I could deal with each individual case? WHy
                    case "ProjectSpecsBtnContainer":
                        btnContainer.Q<Button>().clicked += () =>
                        {
                            ProjectSpecsBtnPressed?.Invoke();
                            highlightBar.style.display = DisplayStyle.Flex;
                        };
                        break;
                    case "TaskListBtnContainer":
                        btnContainer.Q<Button>().clicked += () =>
                        {
                            TaskListBtnPressed?.Invoke();
                            highlightBar.style.display = DisplayStyle.Flex;
                        };
                        break;
                    case "InspectionResultsBtnContainer":
                        btnContainer.Q<Button>().clicked += () =>
                        {
                            InspectionResultsBtnPressed?.Invoke();
                            highlightBar.style.display = DisplayStyle.Flex;
                        };
                        // TODO: Enable when integrating inspection results UI
                        btnContainer.Q<Button>().SetEnabled(false);
                        break;
                }

                button.RegisterCallback<MouseOverEvent>((evt) =>
                {
                    icon.style.unityBackgroundImageTintColor = amber;
                    label.style.color = amber;
                });

                button.RegisterCallback<MouseOutEvent>((evt) =>
                {
                    icon.style.unityBackgroundImageTintColor = Color.white;
                    label.style.color = Color.white;
                });
            }


            List<Button> defaultButtonArray = root.Query<Button>().ToList();
            foreach (Button button in defaultButtonArray)
            {
                switch (button.name)
                {
                    case "BtnHelp":
                        button.clicked += () => HelpBtnPressed?.Invoke();
                        break;
                    case "BtnSettings":
                        button.clicked += () => SettingsButtonPressed?.Invoke();
                        break;
                }

                // Replace with class selector switching
                button.RegisterCallback<MouseOverEvent>((evt) =>
                {
                    button.style.unityBackgroundImageTintColor = amber;
                });

                button.RegisterCallback<MouseOutEvent>((evt) =>
                {
                    button.style.unityBackgroundImageTintColor = Color.white;
                });
            }
        }
    }
}
