using NUnit.Framework;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

public class TerminateCablesQuizTests
{
    // Setup objects
    private GameObject objMenu;
    private TerminateCablesQuizMenuController controller;
    private VisualElement rootContainer;

    // Event listeners
    private bool isMenuOpenedEventInvoked;
    private bool isMenuClosedEventInvoked;
    private bool isCloseButtonPressedEventInvoked;
    private bool isBackButtonPressedEventInvoked;
    private bool isCorrectAnswerEventInvoked;
    private bool isQuizFinishedEventInvoked;
    private string toastMessage;
    private ToastMessageType toastMessageType;
    private float toastTimeout;

    private VisualElement backButtonContainer;
    private VisualElement closeButtonContainer;
    private Label instructionsContainer;

    private Button optionAButton;
    private Button optionBButton;
    private Button optionCButton;

    private const string TitleLabelName = "titleLabel";
    private const string BackButtonContainerName = "BackBtnContainer";
    private const string CloseButtonName = "BtnClose";

    private const string OptionAButtonName = "BtnOptionA";
    private const string OptionBButtonName = "BtnOptionB";
    private const string OptionCButtonName = "BtnOptionC";

    private const string InstructionsLabelName = "LabelInstructions";
    private const string UnsheathInstructionsText = "What is the correct amount of outer sheathing to remove?";
    private const string SecureInstructionsText = "When securing the cable in the box, how much sheathing should be visible past the clamp?";
    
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

    private const ToastMessageType ExpectedToastType = ToastMessageType.Error;
    private const float ExpectedToastTimeout = 7f;

    [UnitySetUp]
    [Category("BuildServer")]
    public IEnumerator Setup()
    {
        var panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        var uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/QuizWindow.uxml");

        //UI Doc compnent  
        objMenu = new("Terminate cables Menu Tests");
        var uiDoc = objMenu.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = panelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();

        //controller component
        controller = objMenu.AddComponent<TerminateCablesQuizMenuController>();
        rootContainer = uiDoc.rootVisualElement;
        controller.gameObject.SetActive(true);
        yield return null;

        optionAButton = rootContainer.Q<Button>(OptionAButtonName);
        optionBButton = rootContainer.Q<Button>(OptionBButtonName);
        optionCButton = rootContainer.Q<Button>(OptionCButtonName);
        backButtonContainer = rootContainer.Q<VisualElement>(BackButtonContainerName);
        closeButtonContainer = rootContainer.Q<VisualElement>(CloseButtonName);
        instructionsContainer = rootContainer.Q<Label>(InstructionsLabelName);

        // Event listeners
        isMenuOpenedEventInvoked = false;
        controller.MenuOpened.AddListener(() => isMenuOpenedEventInvoked = true);

        isMenuClosedEventInvoked = false;
        controller.MenuClosed.AddListener(() => isMenuClosedEventInvoked = true);

        isCloseButtonPressedEventInvoked = false;
        controller.CloseButtonPressed.AddListener(() => isCloseButtonPressedEventInvoked = true);

        isBackButtonPressedEventInvoked = false;
        controller.BackButtonPressed.AddListener(() => isBackButtonPressedEventInvoked = true);

        isQuizFinishedEventInvoked = false;
        controller.QuizComplete.AddListener(() => isQuizFinishedEventInvoked = true);

        isCorrectAnswerEventInvoked = false;
        controller.AnswerCorrectPressed.AddListener(() => isCorrectAnswerEventInvoked = true);

        toastMessage = string.Empty;
        toastTimeout = 0.0f;
        controller.AnswerIncorrectPressed.AddListener((type, msg, timeout) =>
        {
            toastMessageType = type;
            toastMessage = msg;
            toastTimeout = timeout;
        });
    }

    private void AssertListeners()
    {
        Assert.IsFalse(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);
        Assert.IsFalse(isBackButtonPressedEventInvoked);
        Assert.IsFalse(isCloseButtonPressedEventInvoked);
        Assert.IsFalse(isCorrectAnswerEventInvoked);
        Assert.That(toastMessage == string.Empty);
        Assert.That(toastTimeout == 0.0f);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator IsMenuOpenInvoked()
    {
        AssertListeners();

        controller.DisplayUI(true);
        yield return null;

        Assert.IsTrue(isMenuOpenedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator IsMenuClosedInvoked()
    {
        AssertListeners();

        controller.DisplayUI(false);
        yield return null;

        Assert.IsTrue(isMenuClosedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator IsCorrectAnswerEventCat0Invoked()
    {
        AssertListeners();
        controller.DisplayUI(true);

        var correctCat0Click = new NavigationSubmitEvent()
        {
            target = optionCButton
        };
        optionCButton.SendEvent(correctCat0Click);
        yield return null;

        Assert.IsTrue(isCorrectAnswerEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator IsIncorrectAnswerEventCat0Invoked()
    {
        AssertListeners();
        controller.DisplayUI(true);
        
        var optionBIncorrectClick = new NavigationSubmitEvent()
        {
            target = optionBButton
        };
        
        optionBButton.SendEvent(optionBIncorrectClick);
        yield return null;
        
        Assert.AreEqual(ExpectedToastTimeout, toastTimeout);
        Assert.AreEqual(ExpectedToastType, toastMessageType);
        Assert.AreEqual(Cat0Feedback, toastMessage);
        
        var optionAIncorrectClick = new NavigationSubmitEvent()
        {
            target = optionAButton
        };
        
        optionAButton.SendEvent(optionAIncorrectClick);
        yield return null;
        
        Assert.AreEqual(ExpectedToastTimeout, toastTimeout);
        Assert.AreEqual(ExpectedToastType, toastMessageType);
        Assert.AreEqual(Cat0Feedback, toastMessage);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator IsCorrectAnswerEventCat1Invoked()
    {
        AssertListeners();
        controller.DisplayUI(true);

        var correctCat0Click = new NavigationSubmitEvent()
        {
            target = optionCButton
        };
        optionCButton.SendEvent(correctCat0Click);
        isCorrectAnswerEventInvoked = false;
        var correctCat1Click = new NavigationSubmitEvent()
        {
            target = optionBButton
        };
        optionBButton.SendEvent(correctCat1Click);
        yield return null;

        Assert.IsTrue(isCorrectAnswerEventInvoked);

    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator IsIncorrectAnswerEventCat1Invoked()
    {
        AssertListeners();
        controller.DisplayUI(true);

        // Simulate completing the first half of the quiz
        var correctCat0Click = new NavigationSubmitEvent()
        {
            target = optionCButton
        };
        
        optionCButton.SendEvent(correctCat0Click);
        yield return null;
        
        var optionAIncorrectClick = new NavigationSubmitEvent()
        {
            target = optionAButton
        };
        
        optionAButton.SendEvent(optionAIncorrectClick);
        yield return null;
        
        Assert.AreEqual(ExpectedToastType, toastMessageType);
        Assert.AreEqual(ExpectedToastTimeout, toastTimeout);
        Assert.AreEqual(Cat1ButtonAFeedback, toastMessage);
        
        var optionCIncorrectClick = new NavigationSubmitEvent()
        {
            target = optionCButton
        };
        
        optionCButton.SendEvent(optionCIncorrectClick);
        yield return null;
        
        Assert.AreEqual(ExpectedToastType, toastMessageType);
        Assert.AreEqual(ExpectedToastTimeout, toastTimeout);
        Assert.AreEqual(Cat1ButtonCFeedback, toastMessage);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator BackButtonPressedInvoked()
    {
        AssertListeners();

        var backButton = backButtonContainer.Q<Button>();
        var backButtonClick = new NavigationSubmitEvent()
        {
            target = backButton
        };

        backButton.SendEvent(backButtonClick);
        yield return null;

        Assert.IsTrue(isBackButtonPressedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator CloseButtonPressedInvoked()
    {
        AssertListeners();

        var closeButton = closeButtonContainer.Q<Button>();
        var closeButtonClick = new NavigationSubmitEvent()
        {
            target = closeButton
        };

        closeButton.SendEvent(closeButtonClick);
        yield return null;

        Assert.IsTrue(isCloseButtonPressedEventInvoked);
    }


    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator QuizCompleteEventInvoked()
    {
        AssertListeners();
        controller.DisplayUI(true);

        var correctCat0Click = new NavigationSubmitEvent()
        {
            target = optionCButton
        };
        optionCButton.SendEvent(correctCat0Click);
        var correctCat1Click = new NavigationSubmitEvent()
        {
            target = optionBButton
        };
        optionBButton.SendEvent(correctCat1Click);
        yield return null;
        Assert.IsTrue(isQuizFinishedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator TextCategory0DisplayCorrect()
    {
        AssertListeners();
        controller.DisplayUI(true);
        yield return null;
        Assert.AreEqual(optionAButton.Q<Label>().text, Cat0ButtonAText);
        Assert.AreEqual(optionBButton.Q<Label>().text, Cat0ButtonBText);
        Assert.AreEqual(optionCButton.Q<Label>().text, Cat0ButtonCText);
        Assert.AreEqual(instructionsContainer.text, UnsheathInstructionsText);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator TextCategory1DisplayCorrect()
    {

        AssertListeners();
        controller.DisplayUI(true);
        var correctCat0Click = new NavigationSubmitEvent()
        {
            target = optionCButton
        };
        optionCButton.SendEvent(correctCat0Click);
        controller.DisplayUI(true);
        yield return null;

        Assert.AreEqual(optionAButton.Q<Label>().text, Cat1ButtonAText);
        Assert.AreEqual(optionBButton.Q<Label>().text, Cat1ButtonBText);
        Assert.AreEqual(optionCButton.Q<Label>().text, Cat1ButtonCText);
        Assert.AreEqual(instructionsContainer.text, SecureInstructionsText);
    }
}

