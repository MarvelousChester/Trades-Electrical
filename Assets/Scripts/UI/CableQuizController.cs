using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class CableQuizController : MonoBehaviour
    {
        [field: SerializeField] public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuClosed { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent BackButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseToast { get; private set; } = new();
        [field: SerializeField] public UnityEvent<ToastMessageType> OpenToast { get; private set; } = new();
        [field: SerializeField] public UnityEvent<string> SetToastMessage { get; private set; } = new();
        [field: SerializeField] public UnityEvent QuizFinished { get; private set; } = new();

        private VisualElement rootContainer;
        private VisualElement window;
        private VisualElement bodyMain;
        private VisualElement selectionArray;
        private VisualElement firstCategory;
        private VisualElement secondCategory;

        private readonly ToastMessageType toastMessageType = ToastMessageType.Error;

        private Button correctCableButton;
        private Button correctLengthButton;
        private Button optionAButton;
        private Button optionBButton;
        private Button optionCButton;

        private Label backButtonLabel;
        private Label titleLabel;
        private Label instructionsLabel;

        [SerializeField] private Sprite closeButtonBlack;
        [SerializeField] private Sprite closeButtonWhite;
        [SerializeField] private Sprite backButtonBlack;
        [SerializeField] private Sprite backButtonWhite;

        [SerializeField] private Sprite defaultOptionImage;
        [SerializeField] private Sprite optionARomexImage;
        [SerializeField] private Sprite optionBRomexImage;
        [SerializeField] private Sprite optionCsimImage;
        
        [SerializeField] private Sprite optionACutLength12;
        [SerializeField] private Sprite optionBCutLength16;
        [SerializeField] private Sprite optionCCutLength20;

        [SerializeField] private Sprite firstStepActive;
        [SerializeField] private Sprite secondStepActive;
        [SerializeField] private Sprite firstStepInactive;
        [SerializeField] private Sprite secondStepInactive;

        private const string MainWindowName = "Window";
        private const string BodyMainName = "BodyMain";
        private const string SelectionArrayName = "SelectionArray";
        private const string FirstCategoryName = "Category0";
        private const string SecondCategoryName = "Category1";
        private const string TitleLabelName = "titleLabel";
        private const string BackButtonContainerName = "BackBtnContainer";
        private const string CloseButtonName = "BtnClose";
        private const string OptionButtonImageName = "ImageOption";

        private const string OptionAButtonName = "BtnOptionA";
        private const string OptionBButtonName = "BtnOptionB";
        private const string OptionCButtonName = "BtnOptionC";

        private const string CorrectCableName = "BtnOptionA";
        private const string CorrectLengthName = "BtnOptionB";

        private const string InstructionsLabelName = "LabelInstructions";
        private const string SupplyCableInstructionsText = "Select the appropriate supply cable for this project";
        private const string LengthInstructionsText = "How far past the box should you cut the cable?";

        private const string TitleLabelText = "Supply Cable to Boxes";
        private const string BackButtonLabelText = "Run Supply Cable";
        private const string FirstStepText = "Select Supply Cable";
        private const string SecondStepText = "Cut Cable";

        private const string OptionASupplyCableText = "14/2 NMD90 Electrical Cable";
        private const string OptionBSupplyCableText = "14/3 NMD90 Electrical Cable";
        private const string OptionCSupplyCableText = "12/2 NMD90 Electrical Cable";

        private const string OptionALengthText = "12\" or 305mm past box";
        private const string OptionBLengthText = "16\" or 406mm past box";
        private const string OptionCLengthText = "20\" or 508mm past box";

        private const string SupplyCableToastMessageText =
            "Oops! The cable selected is NOT appropriate for the application";

        private const string CableLengthToastMessageText =
            "Oops! The cable length selected is NOT appropriate for the application";

        private readonly Color lightOrange = new(1.0f, 0.753f, 0.035f);
        private readonly Color lightGrey = new(0.4150943f, 0.4150943f, 0.4150943f);
        private readonly Color red = new(0.69f, 0.0f, 0.125f, 0.45f);
        private readonly Color darkGrey = new(0.1764706f, 0.1764706f, 0.1764706f);
        private readonly Color activeTextBlack = new(0.10588235f, 0.10588235f, 0.10588235f);
        private readonly Color inactiveTextGrey = new(0.70196f, 0.70196f, 0.70196f);

        private const int HideToastMessageAfterSeconds = 3;

        private bool isSelectingCableType = true;
        private bool isCloseMessageCoroutineComplete;
        private bool isFirstToastHandshakeComplete;

        private void Start()
        {
            InitUI();
            DisplayMenu(false);
        }

        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            MenuInitialized?.Invoke(rootContainer);
            window = rootContainer.Q<VisualElement>(MainWindowName);
            bodyMain = window.Q<VisualElement>(BodyMainName);

            // Close button events
            var closeButton = rootContainer.Q<Button>(CloseButtonName);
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
                ResetOptionContainerState();
                CloseButtonPressed?.Invoke();
                DisplayMenu(false);
            };

            // Back button events
            var backButtonContainer = rootContainer.Q<VisualElement>(BackButtonContainerName);
            var backButton = backButtonContainer.Q<Button>();
            backButtonLabel = backButtonContainer.Q<Label>();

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
                ResetOptionContainerState();
                BackButtonPressed?.Invoke();
                DisplayMenu(false);
            };

            // Option button events
            optionAButton = rootContainer.Q<Button>(OptionAButtonName);
            optionBButton = rootContainer.Q<Button>(OptionBButtonName);
            optionCButton = rootContainer.Q<Button>(OptionCButtonName);

            SetOptionButtonCommonCallbacks(optionAButton);
            SetOptionButtonCommonCallbacks(optionBButton);
            SetOptionButtonCommonCallbacks(optionCButton);

            // One-time fetch
            correctCableButton = rootContainer.Q<Button>(CorrectCableName);
            correctLengthButton = rootContainer.Q<Button>(CorrectLengthName);
            instructionsLabel = rootContainer.Q<Label>(InstructionsLabelName);
            firstCategory = rootContainer.Q<VisualElement>(FirstCategoryName);
            secondCategory = rootContainer.Q<VisualElement>(SecondCategoryName);
            titleLabel = rootContainer.Q<Label>(TitleLabelName);
            selectionArray = rootContainer.Q<VisualElement>(SelectionArrayName);

            // One-time menu information setup
            SetInitialMenuInformation();
            SetSupplyCableTypeInformation();
            OnlyEnableCurrentCategory();
        }

        public void DisplayMenu(bool display)
        {
            if (display)
            {
                MenuOpened?.Invoke();
                rootContainer.style.display = DisplayStyle.Flex;
                window.style.display = DisplayStyle.Flex;
                bodyMain.style.display = DisplayStyle.Flex;
            }
            else
            {
                MenuClosed?.Invoke();
                rootContainer.style.display = DisplayStyle.None;
                window.style.display = DisplayStyle.None;
                bodyMain.style.display = DisplayStyle.None;
            }
        }

        private void SetOptionButtonCommonCallbacks(Button button)
        {
            button.RegisterCallback<MouseDownEvent>((evt) =>
            {
                button.style.backgroundColor = lightGrey;
                UIHelper.UpdateBorderColor(button, Color.white);
            }, TrickleDown.TrickleDown);

            button.RegisterCallback<MouseOverEvent>((evt) => { UIHelper.UpdateBorderColor(button, lightOrange); });
            button.RegisterCallback<MouseOutEvent>((evt) => { UIHelper.UpdateBorderColor(button, Color.black); });

            button.clicked += () => { HandleButtonClick(button); };
        }

        private void HandleButtonClick(Button button)
        {
            if (isSelectingCableType)
            {
                if (button == correctCableButton)
                {
                    isSelectingCableType = false;
                    ResetOptionContainerState();
                    OnlyEnableCurrentCategory();
                    SetCableLengthInformation();
                    SetToastMessage?.Invoke(CableLengthToastMessageText);
                }
                else
                {
                    if (!isFirstToastHandshakeComplete)
                    {
                        SetToastMessage?.Invoke(SupplyCableToastMessageText);
                        isFirstToastHandshakeComplete = true;
                    }

                    HandleErrorSelection(button);
                }
            }
            else // Cable length quiz
            {
                if (button == correctLengthButton)
                {
                    ResetOptionContainerState();
                    QuizFinished?.Invoke();
                    DisplayMenu(false);
                }
                else
                {
                    HandleErrorSelection(button);
                }
            }
        }

        private void HandleErrorSelection(Button buttonSelected)
        {
            ResetOptionContainerState();
            OpenToast?.Invoke(toastMessageType);
            buttonSelected.style.backgroundColor = red;
            StartCoroutine(nameof(CloseMessageAfterSeconds));
        }

        private void SetInitialMenuInformation()
        {
            titleLabel.text = TitleLabelText;
            backButtonLabel.text = BackButtonLabelText;
            firstCategory.Q<Label>().text = FirstStepText;
            secondCategory.Q<Label>().text = SecondStepText;
        }

        private void OnlyEnableCurrentCategory()
        {
            if (isSelectingCableType)
            {
                firstCategory.SetEnabled(true);
                firstCategory.style.backgroundImage = new StyleBackground(firstStepActive);
                firstCategory.Q<Label>().style.color = activeTextBlack;

                secondCategory.SetEnabled(false);
                secondCategory.style.backgroundImage = new StyleBackground(secondStepInactive);
                secondCategory.Q<Label>().style.color = inactiveTextGrey;
            }
            else
            {
                secondCategory.SetEnabled(true);
                secondCategory.style.backgroundImage = new StyleBackground(secondStepActive);
                secondCategory.Q<Label>().style.color = activeTextBlack;

                firstCategory.SetEnabled(false);
                firstCategory.style.backgroundImage = new StyleBackground(firstStepInactive);
                firstCategory.Q<Label>().style.color = inactiveTextGrey;
            }
        }

        private void SetSupplyCableTypeInformation()
        {
            instructionsLabel.text = SupplyCableInstructionsText;

            optionAButton.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                new StyleBackground(optionARomexImage);
            optionBButton.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                new StyleBackground(optionBRomexImage);
            optionCButton.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                new StyleBackground(optionCsimImage);

            var selectionButtons = selectionArray.Query<Button>().ToList();

            foreach (var button in selectionButtons)
            {
                var optionButtonImage = button.Q<VisualElement>(OptionButtonImageName);

                // Set cable option images to scale-to-fit
                optionButtonImage.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
                optionButtonImage.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center);
                optionButtonImage.style.backgroundRepeat = new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat);
                optionButtonImage.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
            }

            var optionALabel = optionAButton.Q<Label>();
            var optionBLabel = optionBButton.Q<Label>();
            var optionCLabel = optionCButton.Q<Label>();

            optionALabel.text = OptionASupplyCableText;
            optionBLabel.text = OptionBSupplyCableText;
            optionCLabel.text = OptionCSupplyCableText;
        }

        private void SetCableLengthInformation()
        {
            instructionsLabel.text = LengthInstructionsText;

            optionAButton.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                new StyleBackground(optionACutLength12);
            optionBButton.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                new StyleBackground(optionBCutLength16);
            optionCButton.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                new StyleBackground(optionCCutLength20);

            var selectionButtons = selectionArray.Query<Button>().ToList();

            foreach (var button in selectionButtons)
            {
                var optionButtonImage = button.Q<VisualElement>(OptionButtonImageName);

                // Reset default option image scale mode to stretch-to-fill
                optionButtonImage.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Left);
                optionButtonImage.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Top);
                optionButtonImage.style.backgroundRepeat = new BackgroundRepeat(Repeat.Repeat, Repeat.Repeat);
                optionButtonImage.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            }

            var optionALabel = optionAButton.Q<Label>();
            var optionBLabel = optionBButton.Q<Label>();
            var optionCLabel = optionCButton.Q<Label>();

            optionALabel.text = OptionALengthText;
            optionBLabel.text = OptionBLengthText;
            optionCLabel.text = OptionCLengthText;
        }

        private void ResetOptionContainerState()
        {
            var selectionButtons = selectionArray.Query<Button>().ToList();

            foreach (var button in selectionButtons)
            {
                button.style.backgroundColor = darkGrey;
                UIHelper.UpdateBorderColor(button, Color.black);
            }

            StopCloseMessageCoroutine();
        }

        private IEnumerator CloseMessageAfterSeconds()
        {
            yield return new WaitForSeconds(HideToastMessageAfterSeconds);
            CloseToast?.Invoke();
            isCloseMessageCoroutineComplete = true;
        }

        private void StopCloseMessageCoroutine()
        {
            StopCoroutine(nameof(CloseMessageAfterSeconds));

            if (!isCloseMessageCoroutineComplete)
            {
                CloseToast?.Invoke();
            }

            isCloseMessageCoroutineComplete = false;
        }
    }
}