using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class TerminateCablesQuizMenuController : MonoBehaviour
    {
        // Unity Events 
        [field: SerializeField] public UnityEvent<VisualElement> MenuInitialized { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuOpened { get; private set; } = new();
        [field: SerializeField] public UnityEvent MenuClosed { get; private set; } = new();
        [field: SerializeField] public UnityEvent CloseButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent BackButtonPressed { get; private set; } = new();
        [field: SerializeField] public UnityEvent AnswerCorrectPressed { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent<ToastMessageType, string, float> AnswerIncorrectPressed { get; private set; } = new();

        [field: SerializeField] public UnityEvent QuizComplete { get; private set; } = new();

        // TODO: refactor to use reusable style selectors
        [SerializeField] private Sprite closeButtonBlack;
        [SerializeField] private Sprite closeButtonWhite;
        [SerializeField] private Sprite backButtonBlack;
        [SerializeField] private Sprite backButtonWhite;

        [FormerlySerializedAs("catagory0Yellow")] [SerializeField]
        private Sprite category0YellowBreadcrumb;

        [FormerlySerializedAs("catagory0Grey")] [SerializeField]
        private Sprite category0GreyBreadcrumb;

        [FormerlySerializedAs("catagory1Yellow")] [SerializeField]
        private Sprite category1YellowBreadcrumb;

        [FormerlySerializedAs("catagory1Grey")] [SerializeField]
        private Sprite category1GreyBreadcrumb;

        // Cable Sheathing Knowledge Check Sprites
        [SerializeField] private Sprite remove3InchesSheathingImage;
        [SerializeField] private Sprite remove5InchesSheathingImage;
        [SerializeField] private Sprite remove10InchesSheathingImage;

        // Secure Cables Knowledge Check Sprites
        [SerializeField] private Sprite tooLittleSecureCableImage;
        [SerializeField] private Sprite justRightSecureCableImage;
        [SerializeField] private Sprite tooMuchSecureCableImage;

        // Utility UI Elements
        private VisualElement rootContainer;
        private VisualElement bodyMain;
        private VisualElement category0Container;
        private VisualElement category1Container;
        private VisualElement selectionArray;
        private VisualElement backBtnContainer;

        private Label windowTitle;
        private Label category0Label;
        private Label category1Label;
        private Label instructionsLabel;

        // UI Elements Names
        // TODO: Use common IDs from UIHelper class
        //       This will require refactoring the UXML Template to align with past UI standardization
        private const string CloseButtonName = "BtnClose";
        private const string BackButtonName = "BackBtnContainer";
        private const string ButtonAName = "BtnOptionA";
        private const string ButtonBName = "BtnOptionB";
        private const string ButtonCName = "BtnOptionC";
        private const string MainBodyName = "BodyMain";
        private const string WindowTitleLabelName = "titleLabel";
        private const string InstructionTextName = "LabelInstructions";
        private const string Category0TextName = "LabelCat0";
        private const string Category1TextName = "LabelCat1";
        private const string Category0ElementName = "Category0";
        private const string Category1ElementName = "Category1";
        private const string OptionButtonImageName = "ImageOption";
        private const string SelectionArrayName = "SelectionArray";

        // Knowledge Check Content
        private const string Cat0Feedback =
            "Try again! CEC rule 12-3000(6) requires 150mm free conductor, measured from the face of the box.";
        
        private const string Cat1ButtonAFeedback =
            "Try again! 2\" of sheathing past the clamp will make it difficult to work with these conductors in such a small space.";
        
        private const string Cat1ButtonCFeedback =
            "Try again! CEC rules 2-026 and 2-112 require that conductors be protected by sheathing in this situation.";
        
        private const string Cat0ButtonAText = "Remove 2-3\" or 50-75mm of cable sheathing";
        private const string Cat0ButtonBText = "Remove 4-6\" or 100-150mm of cable sheathing";
        private const string Cat0ButtonCText = "Remove 8-10\" or 200-250mm of cable sheathing ";
        
        private const string Cat1ButtonAText = "2\" or 50mm of sheathing visible";
        private const string Cat1ButtonBText = "¼\" or 6mm of sheathing visible ";
        private const string Cat1ButtonCText = "No sheathing visible ";
        
        private const string WindowTitleText = "Terminate Cables In Box";
        private const string QuestionCat0Text = "What is the correct amount of outer sheathing to remove?";
        private const string QuestionCat1Text =
            "When securing the cable in the box, how much sheathing should be visible past the clamp?";

        private const string Category0TabText = "Unsheath Cables";
        private const string Category1TabText = "Secure Cables";
        private const string BackButtonText = "Run Supply Cables";
        
        private const ToastMessageType ToastType = ToastMessageType.Error;
        private const float ToastTimeout = 7f; // TODO: discuss appropriate timing based on custom feedback
        private string toastText;

        private bool isQuestion1Complete;

        // TODO: Refactor to use style selectors and common color variables in UI templates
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
            // TODO: Refactor to inherit parent functionality and properties from MenuController class
            rootContainer = GetComponent<UIDocument>().rootVisualElement;
            MenuInitialized?.Invoke(rootContainer);
            bodyMain = rootContainer.Q<VisualElement>(MainBodyName);
            windowTitle = rootContainer.Q<Label>(WindowTitleLabelName);
            instructionsLabel = rootContainer.Q<Label>(InstructionTextName);
            category0Label = rootContainer.Q<Label>(Category0TextName);
            category1Label = rootContainer.Q<Label>(Category1TextName);
            category0Container = rootContainer.Q<VisualElement>(Category0ElementName);
            category1Container = rootContainer.Q<VisualElement>(Category1ElementName);
            backBtnContainer = rootContainer.Q<VisualElement>(BackButtonName);
            selectionArray = rootContainer.Q<VisualElement>(SelectionArrayName);
            isQuestion1Complete = false;
            category0Label.text = Category0TabText;
            category1Label.text = Category1TabText;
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

            backBtnContainer.Q<Label>().text = BackButtonText;

            //option A button 
            Button OptionABtn = rootContainer.Q<Button>(ButtonAName);
            OptionABtn.RegisterCallback<MouseOverEvent>(evt => { UIHelper.UpdateBorderColor(OptionABtn, amber); });

            OptionABtn.RegisterCallback<MouseOutEvent>(evt => { UIHelper.UpdateBorderColor(OptionABtn, Color.black); });

            OptionABtn.clicked += () =>
            {
                ResetOptionContainerState();
                
                if (isQuestion1Complete)
                {
                    toastText = Cat1ButtonAFeedback;
                }
                else
                {
                    toastText = Cat0Feedback;
                }
                
                AnswerIncorrectPressed?.Invoke(ToastType, toastText, ToastTimeout);
                OptionABtn.style.backgroundColor = red;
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
                    toastText = Cat0Feedback;
                    AnswerIncorrectPressed?.Invoke(ToastType, toastText, ToastTimeout);
                    OptionBBtn.style.backgroundColor = red;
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
                    toastText = Cat1ButtonCFeedback;
                    AnswerIncorrectPressed?.Invoke(ToastType, toastText, ToastTimeout);
                    OptionCBtn.style.backgroundColor = red;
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
                windowTitle.text = WindowTitleText;
                if (isQuestion1Complete)
                {
                    instructionsLabel.text = QuestionCat1Text;
                    category0Container.style.backgroundImage = new StyleBackground(category0GreyBreadcrumb);
                    category1Container.style.backgroundImage = new StyleBackground(category1YellowBreadcrumb);
                    category0Label.style.color = grey;
                    category1Label.style.color = black;
                    OptionABtn.Q<Label>().text = Cat1ButtonAText;
                    OptionBBtn.Q<Label>().text = Cat1ButtonBText;
                    OptionCBtn.Q<Label>().text = Cat1ButtonCText;

                    OptionABtn.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                        new StyleBackground(tooMuchSecureCableImage);
                    OptionBBtn.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                        new StyleBackground(justRightSecureCableImage);
                    OptionCBtn.Q<VisualElement>(OptionButtonImageName).style.backgroundImage =
                        new StyleBackground(tooLittleSecureCableImage);
                }
                else
                {
                    instructionsLabel.text = QuestionCat0Text;
                    category0Container.style.backgroundImage = new StyleBackground(category0YellowBreadcrumb);
                    category1Container.style.backgroundImage = new StyleBackground(category1GreyBreadcrumb);
                    category0Label.style.color = black;
                    category1Label.style.color = grey;
                    OptionABtn.Q<Label>().text = Cat0ButtonAText;
                    OptionBBtn.Q<Label>().text = Cat0ButtonBText;
                    OptionCBtn.Q<Label>().text = Cat0ButtonCText;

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
        }
    }
}