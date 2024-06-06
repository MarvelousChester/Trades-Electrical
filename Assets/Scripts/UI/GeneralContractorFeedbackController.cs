using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class GeneralContractorFeedbackController : MonoBehaviour
    {
        [field: SerializeField]
        public UnityEvent<VisualElement> MenuInitialized { get; set; } = new();

        [SerializeField]
        private Texture feedbackIconCorrect;
        [SerializeField]
        private Texture feedbackIconIncorrect;

        [field: SerializeField]
        public UnityEvent AskFeedbackAgainButtonPressed { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent WindowCloserButtonPressed { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent MenuOpened { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent MenuClosed { get; private set; } = new();

        private VisualElement rootContainer;
        private VisualElement bodyMain;
        public Dictionary<Task, VisualElement> TaskElements { get; } = new();

        private const string AskFeedbackAgainButtonName = "AskAgainBtn";
        private const string AskFeedbackAgainLabelName = "AskAgainLabel";
        private const string WindowCloserButtonName = "WindowCloserBtn";

        private void Start()
        {
            InitUI();
            DisplayMenu(false);
        }

        public void DisplayMenu(bool display)
        {
            if (display)
            {
                MenuOpened.Invoke();
            }
            else
            {
                MenuClosed.Invoke();
            }

            rootContainer.style.display = display ? DisplayStyle.Flex : DisplayStyle.None;
            bodyMain.style.display = DisplayStyle.Flex;
        }

        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            MenuInitialized?.Invoke(rootContainer);
            bodyMain = rootContainer.Q<VisualElement>("FeedbackContainer");
            Color black = new(0.106f, 0.106f, 0.106f);
            Color blue = new(0.302f, 0.322f, 1);

            Button askFeedbackAgainButton = rootContainer.Q<Button>(AskFeedbackAgainButtonName);
            Label askFeedbackAgainLabel = rootContainer.Q<Label>(AskFeedbackAgainLabelName);
            askFeedbackAgainButton.RegisterCallback<MouseOverEvent>((evt) =>
            {
                askFeedbackAgainLabel.style.color = blue;
            });

            askFeedbackAgainButton.RegisterCallback<MouseOutEvent>((evt) =>
            {
                askFeedbackAgainLabel.style.color = black;
            });

            askFeedbackAgainButton.clicked += () =>
            {
                AskFeedbackAgainButtonPressed.Invoke();
            };


            Button windowCloserButton = rootContainer.Q<Button>(WindowCloserButtonName);
            windowCloserButton.clicked += () =>
            {
                WindowCloserButtonPressed.Invoke();
            };

            VisualElement fanBox = rootContainer.Q<VisualElement>("FanBoxContainer");
            VisualElement lightBox = rootContainer.Q<VisualElement>("LightBoxContainer");
            VisualElement outletBox = rootContainer.Q<VisualElement>("OutletBoxContainer");
            VisualElement gangBox = rootContainer.Q<VisualElement>("GangBoxContainer");

            TaskElements.Add(Task.MountFanBox, fanBox);
            TaskElements.Add(Task.MountLightBox, lightBox);
            TaskElements.Add(Task.MountOutletBox, outletBox);
            TaskElements.Add(Task.MountGangBox, gangBox);

            SetFeedback(Task.MountFanBox, true, true);
            SetFeedback(Task.MountLightBox, true, false);
            SetFeedback(Task.MountOutletBox, true, true);
            SetFeedback(Task.MountGangBox, false, true);
        }

        public void SetFeedback(Task task, bool box, bool location)
        {
            SetBackgroundImage(TaskElements[task].Q<VisualElement>("IndicatorBox"), box);
            SetBackgroundImage(TaskElements[task].Q<VisualElement>("IndicatorLocation"), location);
        }

        private void SetBackgroundImage(VisualElement element, bool condition)
        {
            element.style.backgroundImage = (StyleBackground)(condition ? feedbackIconCorrect : feedbackIconIncorrect);
        }

    }
}
