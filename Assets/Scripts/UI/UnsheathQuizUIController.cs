using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class UnsheathQuizUIController : MonoBehaviour
    {
        //unity events
        [field: SerializeField] public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuClosed { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent BackButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent AnswerCorrectPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseToast { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent<ToastMessageType> AnswerIncorrectPressed { get; private set; } = new();

        [field: SerializeField] public UnityEvent QuizComplete { get; private set; } = new();

        //private serialized sprite variables
        [SerializeField] private Sprite closeButtonBlack;
        [SerializeField] private Sprite closeButtonWhite;
        [SerializeField] private Sprite backButtonBlack;
        [SerializeField] private Sprite backButtonWhite;
        [SerializeField] private Sprite catagory0Yellow;
        [SerializeField] private Sprite catagory0Grey;
        [SerializeField] private Sprite catagory1Yellow;
        [SerializeField] private Sprite catagory1Grey;
        [SerializeField] private Sprite remove3InchesSheathingImage;
        [SerializeField] private Sprite remove5InchesSheathingImage;
        [SerializeField] private Sprite remove10InchesSheathingImage;
        [SerializeField] private Sprite tooLittleSecureCableImage;
        [SerializeField] private Sprite justRightSecureCableImage;
        [SerializeField] private Sprite tooMuchSecureCableImage;

        //visual elements
        private VisualElement rootContainer;
        private VisualElement bodyMain;
        private Label windowTitle;
        private VisualElement catagory0;
        private VisualElement catagory1;
        private VisualElement selectionArray;
        private Label catagory0Label;
        private Label catagory1Label;
        private Label Instructions;
        private VisualElement backbtnContainer;

        //visual element component names
        private const string CloseButtonName = "BtnClose";
        private const string BackButtonName = "BackBtnContainer";
        private const string ButtonAName = "BtnOptionA";
        private const string ButtonBName = "BtnOptionB";
        private const string ButtonCName = "BtnOptionC";
        private const string mainBodyName = "BodyMain";
        private const string windowTitleTextName = "titleLabel";
        private const string InstructionTextName = "LabelInstructions";
        private const string catagory0TextName = "LabelCat0";
        private const string catagory1TextName = "LabelCat1";
        private const string catagory0ElementName = "Category0";
        private const string catagory1ElementName = "Category1";
        private const string OptionButtonImageName = "ImageOption";
        private const string SelectionArrayName = "SelectionArray";

        //other variables for functionality
        private bool isQuestion1Complete;
        private const string cat0ButtonAText = "Remove 2-3\" or 50-75mm of cable sheathing";
        private const string cat0ButtonBText = "Remove 4-6\" or 100-150mm of cable sheathing";
        private const string cat0ButtonCText = "Remove 8-10\" or 200-250mm of cable sheathing ";
        private const string cat1ButtonAText = "2\" or 50mm of sheathing visible";
        private const string cat1ButtonBText = "¼\" or 6mm of sheathing visible ";
        private const string cat1ButtonCText = "No sheathing visible ";
        private const string windowTitleText = "Terminate Cables In Box";
        private const string questionCat0Text = "What is the correct amount of outer sheathing to remove?";

        private const string questionCat1Text =
            "When securing the cable in the box, how much sheathing should be visible past the clamp?";

        private const string cat0text = "Unsheath Cables";
        private const string cat1text = "Secure Cables";
        private const string BackButtonText = "Run Supply Cables";
        private readonly ToastMessageType toast = ToastMessageType.Error;
        private const int HideToastMessageAfterSeconds = 3;

        private bool isCloseMessageCoroutineComplete;

        //colors
        private readonly Color amber = new(1.0f, 0.753f, 0.035f, 1.0f);
        private readonly Color grey = new(0.70f, 0.70f, 0.70f, 1.0f);
        private readonly Color darkGrey = new(0.21f, 0.21f, 0.21f, 1.0f);
        private readonly Color black = new(0.0f, 0.0f, 0.0f, 1.0f);
        private readonly Color red = new(0.69f, 0.0f, 0.125f, 0.45f);

        private void Start()
        {
            InitUI();
            DisplayUI(false);
        }

        private void InitUI()
        {
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            MenuInitialized?.Invoke(rootContainer);
            bodyMain = rootContainer.Q<VisualElement>(mainBodyName);
            windowTitle = rootContainer.Q<Label>(windowTitleTextName);
            Instructions = rootContainer.Q<Label>(InstructionTextName);
            catagory0Label = rootContainer.Q<Label>(catagory0TextName);
            catagory1Label = rootContainer.Q<Label>(catagory1TextName);
            catagory0 = rootContainer.Q<VisualElement>(catagory0ElementName);
            catagory1 = rootContainer.Q<VisualElement>(catagory1ElementName);
            backbtnContainer = rootContainer.Q<VisualElement>(BackButtonName);
            selectionArray = rootContainer.Q<VisualElement>(SelectionArrayName);
            isQuestion1Complete = false;
            catagory0Label.text = cat0text;
            catagory1Label.text = cat1text;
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
                ResetOptionContainerState();
                CloseButtonPressed?.Invoke();
                DisplayUI(false);
            };

            // Back button events
            Button backButton = rootContainer.Q<Button>("BtnBack");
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
                DisplayUI(false);
            };

            backbtnContainer.Q<Label>().text = BackButtonText;

            //option A button 
            Button OptionABtn = rootContainer.Q<Button>(ButtonAName);
            OptionABtn.RegisterCallback<MouseOverEvent>(evt => { UIHelper.UpdateBorderColor(OptionABtn, amber); });

            OptionABtn.RegisterCallback<MouseOutEvent>(evt => { UIHelper.UpdateBorderColor(OptionABtn, Color.black); });

            OptionABtn.clicked += () =>
            {
                ResetOptionContainerState();

                //invoke if answer is correct or not here and set is question 1 complete bool
                if (isQuestion1Complete)
                {
                    AnswerIncorrectPressed?.Invoke(toast);
                    OptionABtn.style.backgroundColor = red;
                    StartCoroutine(nameof(CloseMessageAfterSeconds));
                }
                else
                {
                    AnswerIncorrectPressed?.Invoke(toast);
                    OptionABtn.style.backgroundColor = red;
                    StartCoroutine(nameof(CloseMessageAfterSeconds));
                }
            };

            //option B button 
            Button OptionBBtn = rootContainer.Q<Button>(ButtonBName);
            OptionBBtn.RegisterCallback<MouseOverEvent>(evt => { UIHelper.UpdateBorderColor(OptionBBtn, amber); });

            OptionBBtn.RegisterCallback<MouseOutEvent>(evt => { UIHelper.UpdateBorderColor(OptionBBtn, Color.black); });

            OptionBBtn.clicked += () =>
            {
                ResetOptionContainerState();

                //invoke if answer is correct or not here and set is question 1 complete bool
                if (isQuestion1Complete)
                {
                    AnswerCorrectPressed?.Invoke();
                    QuizComplete?.Invoke();
                }
                else
                {
                    AnswerIncorrectPressed?.Invoke(toast);
                    OptionBBtn.style.backgroundColor = red;
                    StartCoroutine(nameof(CloseMessageAfterSeconds));
                }
            };

            //option C button 
            Button OptionCBtn = rootContainer.Q<Button>(ButtonCName);
            OptionCBtn.RegisterCallback<MouseOverEvent>(evt => { UIHelper.UpdateBorderColor(OptionCBtn, amber); });

            OptionCBtn.RegisterCallback<MouseOutEvent>(evt => { UIHelper.UpdateBorderColor(OptionCBtn, Color.black); });

            OptionCBtn.clicked += () =>
            {
                ResetOptionContainerState();

                //invoke if answer is correct or not here and set is question 1 complete bool
                if (isQuestion1Complete)
                {
                    AnswerIncorrectPressed?.Invoke(toast);
                    OptionCBtn.style.backgroundColor = red;
                    StartCoroutine(nameof(CloseMessageAfterSeconds));
                }
                else
                {
                    isQuestion1Complete = true;
                    OptionABtn.style.backgroundColor = darkGrey;
                    OptionBBtn.style.backgroundColor = darkGrey;
                    OptionCBtn.style.backgroundColor = darkGrey;
                    AnswerCorrectPressed?.Invoke();
                }
            };
        }

        public void DisplayUI(bool display)
        {
            if (display)
            {
                Button OptionCBtn = rootContainer.Q<Button>(ButtonCName);
                Button OptionBBtn = rootContainer.Q<Button>(ButtonBName);
                Button OptionABtn = rootContainer.Q<Button>(ButtonAName);
                windowTitle.text = windowTitleText;
                if (isQuestion1Complete)
                {
                    Instructions.text = questionCat1Text;
                    catagory0.style.backgroundImage = new StyleBackground(catagory0Grey);
                    catagory1.style.backgroundImage = new StyleBackground(catagory1Yellow);
                    catagory0Label.style.color = grey;
                    catagory1Label.style.color = black;
                    OptionABtn.Q<Label>().text = cat1ButtonAText;
                    OptionBBtn.Q<Label>().text = cat1ButtonBText;
                    OptionCBtn.Q<Label>().text = cat1ButtonCText;

                    OptionABtn.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                        new StyleBackground(tooMuchSecureCableImage);
                    OptionBBtn.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                        new StyleBackground(justRightSecureCableImage);
                    OptionCBtn.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                        new StyleBackground(tooLittleSecureCableImage);
                }
                else
                {
                    Instructions.text = questionCat0Text;
                    catagory0.style.backgroundImage = new StyleBackground(catagory0Yellow);
                    catagory1.style.backgroundImage = new StyleBackground(catagory1Grey);
                    catagory0Label.style.color = black;
                    catagory1Label.style.color = grey;
                    OptionABtn.Q<Label>().text = cat0ButtonAText;
                    OptionBBtn.Q<Label>().text = cat0ButtonBText;
                    OptionCBtn.Q<Label>().text = cat0ButtonCText;

                    OptionABtn.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                        new StyleBackground(remove3InchesSheathingImage);
                    OptionBBtn.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                        new StyleBackground(remove5InchesSheathingImage);
                    OptionCBtn.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                        new StyleBackground(remove10InchesSheathingImage);
                }

                rootContainer.style.display = DisplayStyle.Flex;
                bodyMain.style.display = DisplayStyle.Flex;
                MenuOpened?.Invoke();
            }
            else
            {
                rootContainer.style.display = DisplayStyle.None;
                bodyMain.style.display = DisplayStyle.None;
                MenuClosed?.Invoke();
            }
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