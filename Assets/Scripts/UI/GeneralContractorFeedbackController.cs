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
        public UnityEvent MenuOpened { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent MenuClosed { get; private set; } = new();

        [field: SerializeField] public UnityEvent ShowFeedbackButton { get; private set; } = new();
        [field: SerializeField] public UnityEvent AllBoxMountingTasksCorrect { get; private set; } = new();
        [field: SerializeField] public UnityEvent ClickedOutside { get; private set; } = new();

        private VisualElement rootContainer;
        public Dictionary<Task, VisualElement> TaskElements { get; } = new();

        private bool isMouseOut;

        private void Start()
        {
            InitUI();
            rootContainer.style.display = DisplayStyle.None;
        }

        private void Update()
        {
            const int leftMouseButton = 0;
            // Should not be querying on update!!!
            VisualElement feedbackErrorContainer = rootContainer.Q<VisualElement>("ReviewLabelErrorContainer");
            VisualElement feedbackCorrectContainer = rootContainer.Q<VisualElement>("ReviewLabelCorrectContainer");
            if (Input.GetMouseButtonDown(leftMouseButton))
            {
                // Making sure the window is open before validating mouse click
                if (rootContainer.style.display == DisplayStyle.Flex && isMouseOut)
                {
                    DisplayMenu(false);
                    ClickedOutside?.Invoke();
                }
            }

            if (AllTasksCorrect())
            {
                feedbackErrorContainer.style.display = DisplayStyle.None;
                feedbackCorrectContainer.style.display = DisplayStyle.Flex;
            }
            else
            {
                feedbackErrorContainer.style.display = DisplayStyle.Flex;
                feedbackCorrectContainer.style.display = DisplayStyle.None;
            }
        }

        public void DisplayMenu(bool display)
        {
            if (display)
            {
                MenuOpened.Invoke();
                rootContainer.style.display = DisplayStyle.Flex;
            }
            else
            {
                MenuClosed.Invoke();
                rootContainer.style.display = DisplayStyle.None;

                if (AllTasksCorrect())
                {
                    AllBoxMountingTasksCorrect?.Invoke();
                }
                else
                {
                    ShowFeedbackButton?.Invoke();
                }
            }
        }

        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            MenuInitialized?.Invoke(rootContainer);
            Color black = new(0.106f, 0.106f, 0.106f);
            Color blue = new(0.302f, 0.322f, 1);

            rootContainer.RegisterCallback<MouseOutEvent>((e) => isMouseOut = true, TrickleDown.TrickleDown);
            rootContainer.RegisterCallback<MouseEnterEvent>((e) => isMouseOut = false, TrickleDown.TrickleDown);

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

        private bool AllTasksCorrect()
        {
            bool allCorrect = false;

            foreach (VisualElement element in TaskElements.Values)
            {
                var boxImage = element.Q<VisualElement>("IndicatorBox").style.backgroundImage;
                var locationImage = element.Q<VisualElement>("IndicatorLocation").style.backgroundImage;
                allCorrect = boxImage == (StyleBackground)feedbackIconCorrect &&
                             locationImage == (StyleBackground)feedbackIconCorrect;

                if (!allCorrect) {break; }
            }

            return allCorrect;
        }
    }
}
