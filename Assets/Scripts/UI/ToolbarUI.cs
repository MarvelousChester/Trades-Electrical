using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    [RequireComponent(typeof(UIDocument))]
    public class ToolbarUI : MonoBehaviour
    {
        [field: SerializeField] public UnityEvent<VisualElement> ToolbarInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent ToolbarOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent ToolbarHidden { get; private set; } = new();
        [field: SerializeField] public UnityEvent ProjectSpecsBtnPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent TaskListBtnPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent InspectionResultsBtnPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent HelpBtnPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent SettingsBtnPressed { get; private set; } = new();

        private readonly Color amber = new(1.0f, 0.753f, 0.035f, 1.0f);
        private VisualElement toolbar;
        private TemplateContainer closeTab;
        private List<VisualElement> optionButtonArray;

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

            SetupOptionButtons(toolbar.Q<VisualElement>("OptionsBackground"));

            Button hideBtn = toolbar.Q<Button>("BtnHideToolbar");
            hideBtn.clicked += Hide;

            Button showBtn = closeTab.Q<Button>("BtnOpenToolbar");
            showBtn.clicked += Show;

            ToolbarInitialized?.Invoke(rootElement);
        }

        /// <summary>
        /// Invoked by <see cref="BoxMounter.OnMountConfirm"/>
        ///            <see cref="ItemSelectionMenuController.CloseButtonPressed"/>
        ///            <see cref="TaskSelectionMenuController.MenuOpened"/>
        ///            <see cref="TaskSelectionMenuController.CloseButtonPressed"/>
        ///            <see cref="TaskHandler.previewingMountLocations"/>
        /// </summary>
        public void FocusOnSelectedBtn(string btnName)
        {
            Button taskListBtn = toolbar.Q<VisualElement>("TaskListBtnContainer").Q<Button>();
            Button projectSpecsBtn = toolbar.Q<VisualElement>("ProjectSpecsBtnContainer").Q<Button>();
            Button inspectionResultsBtn = toolbar.Q<VisualElement>("InspectionResultsBtnContainer").Q<Button>();
            switch(btnName)
            {
                case "TaskList":
                    taskListBtn.SetEnabled(true);
                    projectSpecsBtn.SetEnabled(false);
                    inspectionResultsBtn.SetEnabled(false);
                    break;
                case "ProjectSpecs":
                    taskListBtn.SetEnabled(false);
                    projectSpecsBtn.SetEnabled(true);
                    inspectionResultsBtn.SetEnabled(false);
                    break;
                case "InspectionResults":
                    taskListBtn.SetEnabled(false);
                    projectSpecsBtn.SetEnabled(false);
                    inspectionResultsBtn.SetEnabled(true);
                    break;
            }
        }

        /// <summary>
        /// Invoked by <see cref="TaskHandler.PrewievMountingLocations"/>
        /// </summary>
        public void DisableSelectedBtn(string btnName)
        {
            Button taskListBtn = toolbar.Q<VisualElement>("TaskListBtnContainer").Q<Button>();
            Button projectSpecsBtn = toolbar.Q<VisualElement>("ProjectSpecsBtnContainer").Q<Button>();
            Button inspectionResultsBtn = toolbar.Q<VisualElement>("InspectionResultsBtnContainer").Q<Button>();
            switch(btnName)
            {
                case "TaskList":
                    taskListBtn.SetEnabled(false);
                    break;
                case "ProjectSpecs":
                    projectSpecsBtn.SetEnabled(false);
                    break;
                case "InspectionResults":
                    inspectionResultsBtn.SetEnabled(false);
                    break;
            }
        }

        /// <summary>
        /// Invoked by <see cref="BoxMounter.OnMountConfirm"/>
        ///            <see cref="TaskSelectionMenuController.CloseButtonPressed"/>
        ///            <see cref="RunSupplyCableController.CloseButtonPressed"/=>
        ///            <see cref="SupplyCableSelectionMenuController.RouteSelected"/> 
        ///            <see cref="SupplyCableSelectionMenuController.CloseButtonPressed"/>
        /// </summary>
        public void ResetFocus(){
            Button taskListBtn = toolbar.Q<VisualElement>("TaskListBtnContainer").Q<Button>();
            Button projectSpecsBtn = toolbar.Q<VisualElement>("ProjectSpecsBtnContainer").Q<Button>();
            Button inspectionResultsBtn = toolbar.Q<VisualElement>("InspectionResultsBtnContainer").Q<Button>();
            taskListBtn.SetEnabled(true);
            projectSpecsBtn.SetEnabled(true);
            // TODO: Enable when integrating inspection results UI
            inspectionResultsBtn.SetEnabled(false);
        } 
        
        private void SetupOptionButtons(VisualElement root)
        {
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
                        button.clicked += () => SettingsBtnPressed?.Invoke();
                        break;
                }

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
