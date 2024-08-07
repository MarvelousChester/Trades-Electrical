using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

public class CableQuizMenuTests
{
    // Setup objects
    private GameObject objMenu;
    private CableQuizController controller;
    private VisualElement rootContainer;

    // Event listeners
    private bool isMenuOpenedEventInvoked;
    private bool isMenuClosedEventInvoked;
    private bool isCloseButtonPressedEventInvoked;
    private bool isBackButtonPressedEventInvoked;
    private bool isCloseToastEventInvoked;
    private bool isQuizFinishedEventInvoked;
    private bool isOpenToastEventInvoked;

    private VisualElement firstCategory;
    private VisualElement secondCategory;
    private VisualElement backButtonContainer;

    private Button optionAButton;
    private Button optionBButton;
    private Button optionCButton;

    private const string FirstCategoryName = "Category0";
    private const string SecondCategoryName = "Category1";
    private const string TitleLabelName = "titleLabel";
    private const string BackButtonContainerName = "BackBtnContainer";
    private const string CloseButtonName = "BtnClose";

    private const string OptionAButtonName = "BtnOptionA";
    private const string OptionBButtonName = "BtnOptionB";
    private const string OptionCButtonName = "BtnOptionC";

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

    [UnitySetUp]
    [Category("BuildServer")]
    public IEnumerator Setup()
    {
        // Setup main panel and visual tree asset
        var panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        var uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/QuizWindow.uxml");

        // Setup UI Doc
        objMenu = new("Cable Quiz Menu Tests");
        var uiDoc = objMenu.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = panelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();

        // Controller setup
        controller = objMenu.AddComponent<CableQuizController>();
        rootContainer = uiDoc.rootVisualElement;
        controller.gameObject.SetActive(true);
        yield return null;

        // One-time fetch
        optionAButton = rootContainer.Q<Button>(OptionAButtonName);
        optionBButton = rootContainer.Q<Button>(OptionBButtonName);
        optionCButton = rootContainer.Q<Button>(OptionCButtonName);
        backButtonContainer = rootContainer.Q<VisualElement>(BackButtonContainerName);
        firstCategory = rootContainer.Q<VisualElement>(FirstCategoryName);
        secondCategory = rootContainer.Q<VisualElement>(SecondCategoryName);

        // Event listeners
        isMenuOpenedEventInvoked = false;
        controller.MenuOpened.AddListener(() => isMenuOpenedEventInvoked = true);

        isMenuClosedEventInvoked = false;
        controller.MenuClosed.AddListener(() => isMenuClosedEventInvoked = true);

        isCloseButtonPressedEventInvoked = false;
        controller.CloseButtonPressed.AddListener(() => isCloseButtonPressedEventInvoked = true);

        isBackButtonPressedEventInvoked = false;
        controller.BackButtonPressed.AddListener(() => isBackButtonPressedEventInvoked = true);

        isCloseToastEventInvoked = false;
        controller.CloseToast.AddListener(() => isCloseToastEventInvoked = true);

        isQuizFinishedEventInvoked = false;
        controller.QuizFinished.AddListener(() => isQuizFinishedEventInvoked = true);

        isOpenToastEventInvoked = false;
        controller.OpenToast.AddListener((_) => isOpenToastEventInvoked = true);
    }

    [TearDown]
    public void TearDown()
    {
        isMenuOpenedEventInvoked = false;
        isMenuClosedEventInvoked = false;
        isBackButtonPressedEventInvoked = false;
        isCloseButtonPressedEventInvoked = false;
        isCloseToastEventInvoked = false;
        isOpenToastEventInvoked = false;
        isQuizFinishedEventInvoked = false;

        Object.Destroy(objMenu);
        objMenu = null;
        controller = null;
        rootContainer = null;
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ShowMenuCheckForInitialValuesTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        var optionALabel = optionAButton.Q<Label>();
        var optionBLabel = optionBButton.Q<Label>();
        var optionCLabel = optionCButton.Q<Label>();
        var titleLabel = rootContainer.Q<Label>(TitleLabelName);
        var backButtonLabel = backButtonContainer.Q<Label>();
        var instructionsLabel = rootContainer.Q<Label>(InstructionsLabelName);
        var firstCategoryLabel = firstCategory.Q<Label>();
        var secondCategoryLabel = secondCategory.Q<Label>();

        // Act
        controller.DisplayMenu(true);
        yield return null;

        // Assert
        Assert.IsTrue(firstCategory.enabledInHierarchy);
        Assert.IsFalse(secondCategory.enabledInHierarchy);
        Assert.AreEqual(FirstStepText, firstCategoryLabel.text);
        Assert.AreEqual(SecondStepText, secondCategoryLabel.text);
        Assert.AreEqual(TitleLabelText, titleLabel.text);
        Assert.AreEqual(BackButtonLabelText, backButtonLabel.text);
        Assert.AreEqual(SupplyCableInstructionsText, instructionsLabel.text);
        Assert.AreEqual(OptionASupplyCableText, optionALabel.text);
        Assert.AreEqual(OptionBSupplyCableText, optionBLabel.text);
        Assert.AreEqual(OptionCSupplyCableText, optionCLabel.text);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ShowMenuTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Act
        controller.DisplayMenu(true);
        yield return null;

        // Assert
        Assert.IsTrue(isMenuOpenedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator HideMenuTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Act
        controller.DisplayMenu(false);
        yield return null;

        // Assert
        Assert.IsTrue(isMenuClosedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator SelectWrongCableOptionTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        controller.DisplayMenu(true);
        yield return null;

        var wrongButtonClick = new NavigationSubmitEvent()
        {
            target = optionBButton
        };

        // Act
        optionBButton.SendEvent(wrongButtonClick);
        yield return null;

        // Assert
        Assert.IsTrue(isCloseToastEventInvoked);
        Assert.IsTrue(isOpenToastEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator SelectCorrectCableOptionTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        var optionALabel = optionAButton.Q<Label>();
        var optionBLabel = optionBButton.Q<Label>();
        var optionCLabel = optionCButton.Q<Label>();
        var instructionsLabel = rootContainer.Q<Label>(InstructionsLabelName);

        controller.DisplayMenu(true);
        yield return null;

        var correctButtonClick = new NavigationSubmitEvent()
        {
            target = optionAButton
        };

        // Act
        optionAButton.SendEvent(correctButtonClick);
        yield return null;

        // Assert
        Assert.IsFalse(firstCategory.enabledInHierarchy);
        Assert.IsTrue(secondCategory.enabledInHierarchy);
        Assert.AreEqual(LengthInstructionsText, instructionsLabel.text);
        Assert.AreEqual(OptionALengthText, optionALabel.text);
        Assert.AreEqual(OptionBLengthText, optionBLabel.text);
        Assert.AreEqual(OptionCLengthText, optionCLabel.text);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator BackButtonTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        var backButton = backButtonContainer.Q<Button>();
        var backButtonClick = new NavigationSubmitEvent()
        {
            target = backButton
        };

        // Act
        backButton.SendEvent(backButtonClick);
        yield return null;

        // Assert
        Assert.IsTrue(isBackButtonPressedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator CloseButtonTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        var closeButton = rootContainer.Q<Button>(CloseButtonName);
        var closeButtonClick = new NavigationSubmitEvent()
        {
            target = closeButton
        };

        // Act
        closeButton.SendEvent(closeButtonClick);
        yield return null;

        // Assert
        Assert.IsTrue(isCloseButtonPressedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }


    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator SelectWrongLengthOptionTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        controller.DisplayMenu(true);
        yield return null;

        var correctCableButtonClick = new NavigationSubmitEvent()
        {
            target = optionAButton
        };

        optionAButton.SendEvent(correctCableButtonClick);
        yield return null;

        var wrongLengthButtonClick = new NavigationSubmitEvent()
        {
            target = optionAButton
        };

        // Act
        optionAButton.SendEvent(wrongLengthButtonClick);
        yield return null;

        // Assert
        Assert.IsTrue(isCloseToastEventInvoked);
        Assert.IsTrue(isOpenToastEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator SelectCorrectLengthOptionTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        controller.DisplayMenu(true);
        yield return null;

        var correctCableButtonClick = new NavigationSubmitEvent()
        {
            target = optionAButton
        };

        optionAButton.SendEvent(correctCableButtonClick);
        yield return null;

        var correctLengthButtonClick = new NavigationSubmitEvent()
        {
            target = optionBButton
        };

        // Act
        optionBButton.SendEvent(correctLengthButtonClick);
        yield return null;

        // Assert
        Assert.IsTrue(isQuizFinishedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }

    private void VerifyInitialValues()
    {
        Assert.IsFalse(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);
        Assert.IsFalse(isBackButtonPressedEventInvoked);
        Assert.IsFalse(isCloseButtonPressedEventInvoked);
        Assert.IsFalse(isCloseToastEventInvoked);
        Assert.IsFalse(isOpenToastEventInvoked);

        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }
}