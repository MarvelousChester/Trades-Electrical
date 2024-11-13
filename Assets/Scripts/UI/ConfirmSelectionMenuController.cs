using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    // TODO:
    // - Remove redundant fields/events/functionality from the generic MenuController
    // - Refactor to allow for a proper relationship with the third workflow that is in development (Install Devices)
    // - Use style selectors instead of in-line styling
    // - Reuse functionality/fields from the UIHelper
    public class ConfirmSelectionMenuController : MonoBehaviour
    {
        [SerializeField]
        private UnityEvent installConfirmButtonPressed = new();
        public UnityEvent InstallConfirmButtonPressed { get => installConfirmButtonPressed; }

        [SerializeField]
        private UnityEvent installRedoButtonPressed = new();
        public UnityEvent InstallRedoButtonPressed { get => installRedoButtonPressed; }

        [SerializeField]
        private UnityEvent qMarkButtonPressed = new();
        public UnityEvent QMarkButtonPressed { get => qMarkButtonPressed; }

        [SerializeField]
        private UnityEvent menuOpened = new();
        public UnityEvent MenuOpened { get => menuOpened; }

        [SerializeField]
        private UnityEvent menuClosed = new();
        public UnityEvent MenuClosed { get => menuClosed; }

        [field: SerializeField]
        public UnityEvent EyeButtonPressed { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent PreviewRedoButtonPressed { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent PreviewConfirmButtonPressed { get; private set; } = new();

        private readonly Color yellow = new(1, 0.8f, 0.2f, 1);
        private readonly Color darkYellow = new(0.408f, 0.325f, 0.071f, 1);

        private VisualElement rootContainer;
        private VisualElement bodyMain;

        private const string ConfirmButtonName = "BtnConfirm";
        private const string RedoButtonName = "BtnRedo";
        private const string QMarkName = "QMark";
        private const string EyeName = "Eye";
        private const string MainLabelName = "MainLabel";
        private const string SecondaryLabelName = "SecondaryLabel";

        private const string ConfirmPreviewLabel = "Confirm";
        private const string RedoPreviewLabel = "No, thanks";
        private const string ConfirmInstallLabel = "Confirm";
        private const string RedoInstallLabel = "Redo";

        private void Start()
        {
            InitUI();
            rootContainer.style.display = DisplayStyle.None;
        }

        public void DisplayMenu(bool display)
        {
            if (display)
            {
                menuOpened.Invoke();
                rootContainer.style.display = DisplayStyle.Flex;
            }
            else
            {
                menuClosed.Invoke();
                rootContainer.style.display = DisplayStyle.None;
            }
        }

        public void DisplayMenu(ConfirmSelectionInfo info)
        {
            HandleConfirmSelectionInfoChange(info);
            menuOpened.Invoke();
            rootContainer.style.display = DisplayStyle.Flex;
        }

        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            bodyMain = rootContainer.Q<VisualElement>("BodyMain");

            // TODO:
            // Use style selectors
            Button confirmButton = rootContainer.Q<Button>(ConfirmButtonName);
            confirmButton.RegisterCallback<MouseOverEvent>((evt) =>
            {
                UIHelper.UpdateBorderColor(confirmButton, Color.white);
            });

            confirmButton.RegisterCallback<MouseOutEvent>((evt) =>
            {
                UIHelper.UpdateBorderColor(confirmButton, yellow);
            });

            Button redoButton = rootContainer.Q<Button>(RedoButtonName);
            redoButton.RegisterCallback<MouseOverEvent>(evt =>
            {
                redoButton.style.backgroundColor = darkYellow;
            });

            redoButton.RegisterCallback<MouseOutEvent>(evt =>
            {
                redoButton.style.backgroundColor = Color.black;
            });
        }

        /// <summary>
        /// A method to change the information of the menu and its state (installing/previewing)
        /// 
        /// Invoked by:
        /// <see cref="TaskHandler.ConfirmInfoChanged"/>
        /// <see cref="SupplyCableSelectionMenuController.ConfirmInfoChanged"/>
        /// <see cref="BoxMountingSelectionMenuController.ConfirmInfoChanged"/>
        /// </summary>
        /// <param name="info">a struct containing all the necessary information to change the state of the menu</param>
        public void HandleConfirmSelectionInfoChange(ConfirmSelectionInfo info)
        {
            ChangeMainLabel(info.MainLabelText);
            ChangeSecondaryLabel(info.SecondaryLabelText);
            ChangeMenuIcon(info.IsPreviewing);
            ChangeButtonsContainer(info.IsPreviewing);
        }

        /// <summary>
        /// A method to change the menu icon based on the state of the application,
        /// previewing or installing
        /// </summary>
        /// <param name="isPreviewing">a flag that indicates if there is a mountable being previewed</param>
        private void ChangeMenuIcon(bool isPreviewing)
        {
            VisualElement qMark = rootContainer.Q<VisualElement>(QMarkName);
            VisualElement eye = rootContainer.Q<VisualElement>(EyeName);

            if (isPreviewing)
            {
                qMark.style.display = DisplayStyle.None;
                eye.style.display = DisplayStyle.Flex;
            }
            else
            {
                qMark.style.display = DisplayStyle.Flex;
                eye.style.display = DisplayStyle.None;
            }
        }
        
        /// <summary>
        /// A method to change the labels of the buttons in the Buttons Container,
        /// as well as modify their respective functionality based on the state of
        /// the application (previewing/installing).
        /// </summary>
        /// <param name="isPreviewing">a flag that indicates if there is a mountable being previewed</param>
        private void ChangeButtonsContainer(bool isPreviewing)
        {
            Button redoButton = rootContainer.Q<Button>(RedoButtonName);
            Button confirmButton = rootContainer.Q<Button>(ConfirmButtonName);

            if (isPreviewing)
            {
                HandleFunctionalityOnButtonClick(redoButton, HandleInstallRedoClicked, HandlePreviewRedoClicked);
                HandleFunctionalityOnButtonClick(confirmButton, HandleInstallConfirmClicked, HandlePreviewConfirmClicked);

                ChangeButtonLabel(confirmButton, ConfirmPreviewLabel);
                ChangeButtonLabel(redoButton, RedoPreviewLabel);
            }
            else
            {
                HandleFunctionalityOnButtonClick(redoButton, HandlePreviewRedoClicked, HandleInstallRedoClicked);
                HandleFunctionalityOnButtonClick(confirmButton, HandlePreviewConfirmClicked, HandleInstallConfirmClicked);

                ChangeButtonLabel(confirmButton, ConfirmInstallLabel);
                ChangeButtonLabel(redoButton, RedoInstallLabel);
            }
        }
        
        // TODO: Reuse SwapButtonFunctionality from UIHelper
        private void HandleFunctionalityOnButtonClick(Button button, Action oldFunctionality, Action newFunctionality)
        {
            // Given that the `clicked` Action works with delegates (add/remove) we need to remove the old functionality,
            // then add the new one
            button.clicked -= newFunctionality; // Ensure that there is no duplicate functionality
            button.clicked -= oldFunctionality;
            button.clicked += newFunctionality;
        }

        private void ChangeMainLabel(string text)
        {
            Label mainLabel = rootContainer.Q<Label>(MainLabelName);

            mainLabel.text = text;
        }

        private void ChangeSecondaryLabel(string text)
        {
            Label secondaryLabel = rootContainer.Q<Label>(SecondaryLabelName);

            secondaryLabel.text = text;
        }

        private void HandleInstallConfirmClicked()
        {
            InstallConfirmButtonPressed?.Invoke();
        }

        private void HandleInstallRedoClicked()
        {
            InstallRedoButtonPressed?.Invoke();
        }

        private void HandlePreviewConfirmClicked()
        {
            PreviewConfirmButtonPressed?.Invoke();
        }

        private void HandlePreviewRedoClicked()
        {
            PreviewRedoButtonPressed?.Invoke();
        }

        private void ChangeButtonLabel(Button button, string newLabelText)
        {
            Label btnLabel = button.Q<VisualElement>().Q<Label>();
            btnLabel.text = newLabelText;
        }
    }
}
