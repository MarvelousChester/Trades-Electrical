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
    private UnsheathQuizUIController controller;
    private VisualElement rootContainer;

    // Event listeners
    private bool isMenuOpenedEventInvoked;
    private bool isMenuClosedEventInvoked;
    private bool isCloseButtonPressedEventInvoked;
    private bool isBackButtonPressedEventInvoked;
    private bool isCorrectAnswerEventInvoked;
    private bool isQuizFinishedEventInvoked;
    private bool isIncorrectEventInvoked;

    private VisualElement backButtonContainer;
    private VisualElement closeButtonContainer;
    private Label InstructionsContainer;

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
    private const string SecurehInstructionsText = "When securing the cable in the box, how much sheathing should be visible past the clamp?";

    private const string cat0ButtonAText = "Remove 2-3\" or 50-75mm of cable sheathing";
    private const string cat0ButtonBText = "Remove 4-6\" or 100-150mm of cable sheathing";
    private const string cat0ButtonCText = "Remove 8-10\" or 200-250mm of cable sheathing ";

    private const string cat1ButtonAText = "2\" or 50mm of sheathing visible";
    private const string cat1ButtonBText = "¼\" or 6mm of sheathing visible ";
    private const string cat1ButtonCText = "No sheathing visible ";

    private readonly ToastMessageType toastTest = ToastMessageType.Error;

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
        controller = objMenu.AddComponent<UnsheathQuizUIController>();
        rootContainer = uiDoc.rootVisualElement;
        controller.gameObject.SetActive(true);
        yield return null;

        optionAButton = rootContainer.Q<Button>(OptionAButtonName);
        optionBButton = rootContainer.Q<Button>(OptionBButtonName);
        optionCButton = rootContainer.Q<Button>(OptionCButtonName);
        backButtonContainer = rootContainer.Q<VisualElement>(BackButtonContainerName);
        closeButtonContainer = rootContainer.Q<VisualElement>(CloseButtonName);
        InstructionsContainer = rootContainer.Q<Label>(InstructionsLabelName);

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

        isIncorrectEventInvoked = false;
        controller.AnswerIncorrectPressed.AddListener((type, msg, timeout) => isIncorrectEventInvoked = true);
    }

    private void SetInitialValues()
    {
        Assert.IsFalse(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);
        Assert.IsFalse(isBackButtonPressedEventInvoked);
        Assert.IsFalse(isCloseButtonPressedEventInvoked);
        Assert.IsFalse(isCorrectAnswerEventInvoked);
        Assert.IsFalse(isIncorrectEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator IsMenuOpenInvoked()
    {
        SetInitialValues();

        controller.DisplayUI(true);
        yield return null;

        Assert.IsTrue(isMenuOpenedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator IsMenuClosedInvoked()
    {
        SetInitialValues();

        controller.DisplayUI(false);
        yield return null;

        Assert.IsTrue(isMenuClosedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator IsCorrectAnswerEventCat0Invoked()
    {
        SetInitialValues();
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
        SetInitialValues();
        controller.DisplayUI(true);


        var incorrectCat0Click = new NavigationSubmitEvent()
        {
            target = optionBButton
        };
        optionBButton.SendEvent(incorrectCat0Click);
        yield return null;
        Assert.IsTrue(isIncorrectEventInvoked);

    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator IsCorrectAnswerEventCat1Invoked()
    {
        SetInitialValues();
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
        SetInitialValues();
        controller.DisplayUI(true);


        var correctCat0Click = new NavigationSubmitEvent()
        {
            target = optionCButton
        };
        optionCButton.SendEvent(correctCat0Click);
        var incorrectCat1Click = new NavigationSubmitEvent()
        {
            target = optionAButton
        };
        optionAButton.SendEvent(incorrectCat1Click);
        yield return null;
        Assert.IsTrue(isIncorrectEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator BackButtonPressedInvoked()
    {
        SetInitialValues();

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
        SetInitialValues();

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
        SetInitialValues();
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
        SetInitialValues();
        controller.DisplayUI(true);
        yield return null;
        Assert.AreEqual(optionAButton.Q<Label>().text, cat0ButtonAText);
        Assert.AreEqual(optionBButton.Q<Label>().text, cat0ButtonBText);
        Assert.AreEqual(optionCButton.Q<Label>().text, cat0ButtonCText);
        Assert.AreEqual(InstructionsContainer.text, UnsheathInstructionsText);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator TextCategory1DisplayCorrect()
    {

        SetInitialValues();
        controller.DisplayUI(true);
        var correctCat0Click = new NavigationSubmitEvent()
        {
            target = optionCButton
        };
        optionCButton.SendEvent(correctCat0Click);
        controller.DisplayUI(true);
        yield return null;

        Assert.AreEqual(optionAButton.Q<Label>().text, cat1ButtonAText);
        Assert.AreEqual(optionBButton.Q<Label>().text, cat1ButtonBText);
        Assert.AreEqual(optionCButton.Q<Label>().text, cat1ButtonCText);
        Assert.AreEqual(InstructionsContainer.text, SecurehInstructionsText);
    }
}

