using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

/// <summary>
///     Provides a test suite for the RunSupplyCableController class, ensuring its UI and functionality work as
///     expected.
/// </summary>
public class RunSupplyCableUITests
{
    // Setup objects
    private GameObject objMenu;
    private RunSupplyCableController uiController;
    private VisualElement rootContainer;

    // Event listeners
    private bool isMenuOpenedEventInvoked = false;
    private bool isMenuClosedEventInvoked = false;
    private bool isCloseButtonPressedEventInvoked = false;
    private bool isBackButtonPressedEventInvoked = false;
    private bool isConnectCablesButtonPressedEventInvoked = false;
    private bool isTerminateCablesButtonPressedEventInvoked = false;
    private bool isShowCableQuizEventInvoked = false;
    private bool isShowTerminateQuizEventInvoked = false;

    // Utility strings to find elements
    private const string CloseButtonName = "BtnClose";
    private const string BackButtonName = "BtnBack";
    private const string ConnectCablesToBoxName = "BtnConnectCablesToBoxes";
    private const string TerminateCablesInBoxName = "BtnTerminateCables";
    private const string TaskNumberStatusLabelName = "TaskCount";
    private const string NotAvailableName = "LabelStatusNotAvailable";
    private const string InProgressName = "LabelStatusInProgress";
    private const string NextTaskName = "LabelStatusNextTask";
    private const string CompleteStatusName = "LabelStatusComplete";

    // Utility integers
    private const int CompletedTerminateTasks = 2;
    private const int CompletedSupplyToBoxesTasks = 3;

    [UnitySetUp]
    public IEnumerator Setup()
    {
        // Setup main panel and visual tree asset
        var panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        var uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/Tasks/RunSupplyCableMenu.uxml");

        if (panelSettings == null) { throw new System.ArgumentNullException(nameof(panelSettings)); }

        if (uxmlTemplate == null) { throw new System.ArgumentNullException(nameof(uxmlTemplate)); }

        // Setup UI Doc
        objMenu = new GameObject("Run Supply Cables Menu Test");
        var uiDoc = objMenu.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = panelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();

        // Controller setup
        uiController = objMenu.AddComponent<RunSupplyCableController>();
        rootContainer = uiDoc.rootVisualElement;
        uiController.gameObject.SetActive(true);
        yield return null;

        // Event listeners setup
        isMenuOpenedEventInvoked = false;
        uiController.MenuOpened.AddListener(() => isMenuOpenedEventInvoked = true);

        isMenuClosedEventInvoked = false;
        uiController.MenuClosed.AddListener(() => isMenuClosedEventInvoked = true);

        isCloseButtonPressedEventInvoked = false;
        uiController.CloseButtonPressed.AddListener(() => isCloseButtonPressedEventInvoked = true);

        isBackButtonPressedEventInvoked = false;
        uiController.BackButtonPressed.AddListener(() => isBackButtonPressedEventInvoked = true);

        isConnectCablesButtonPressedEventInvoked = false;
        uiController.ConnectCablesButtonPressed.AddListener(() => isConnectCablesButtonPressedEventInvoked = true);

        isTerminateCablesButtonPressedEventInvoked = false;
        uiController.TerminateCablesButtonPressed.AddListener(() => isTerminateCablesButtonPressedEventInvoked = true);

        isShowCableQuizEventInvoked = false;
        uiController.ShowCableQuiz.AddListener(() => isShowCableQuizEventInvoked = true);

        isShowTerminateQuizEventInvoked = false;
        uiController.ShowTerminateQuiz.AddListener(() => isShowTerminateQuizEventInvoked = true);
    }

    [TearDown]
    public void TearDown()
    {
        isMenuOpenedEventInvoked = false;
        isMenuClosedEventInvoked = false;
        isCloseButtonPressedEventInvoked = false;
        isBackButtonPressedEventInvoked = false;
        isConnectCablesButtonPressedEventInvoked = false;
        isTerminateCablesButtonPressedEventInvoked = false;
        isShowCableQuizEventInvoked = false;
        isShowTerminateQuizEventInvoked = false;

        Object.Destroy(objMenu);
        objMenu = null;
        uiController = null;
        rootContainer = null;
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ShowMenuTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Act
        uiController.DisplayMenu(true);
        yield return null;

        // Assert
        Assert.IsTrue(isMenuOpenedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator CloseMenuTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Act
        uiController.DisplayMenu(false);
        yield return null;

        // Assert
        Assert.IsTrue(isMenuClosedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator CloseButtonTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        uiController.DisplayMenu(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        var btnClose = rootContainer.Q<Button>(CloseButtonName);
        var btnCloseClick = new NavigationSubmitEvent { target = btnClose };

        // Act
        btnClose.SendEvent(btnCloseClick);
        yield return null;

        // Assert
        Assert.IsTrue(isCloseButtonPressedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator BackButtonTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        uiController.DisplayMenu(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        var btnBack = rootContainer.Q<Button>(BackButtonName);
        var btnBackClick = new NavigationSubmitEvent { target = btnBack };

        // Act
        btnBack.SendEvent(btnBackClick);
        yield return null;

        // Assert
        Assert.IsTrue(isBackButtonPressedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ConnectCablesButtonTest_ShowCableQuiz()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        uiController.DisplayMenu(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        var btnConnectCables = rootContainer.Q<Button>(ConnectCablesToBoxName);
        var btnConnectClick = new NavigationSubmitEvent() { target = btnConnectCables };

        // Act (Cable Quiz)
        btnConnectCables.SendEvent(btnConnectClick);
        yield return null;

        // Assert (Cable Quiz Shown)
        Assert.IsFalse(isConnectCablesButtonPressedEventInvoked);
        Assert.IsTrue(isShowCableQuizEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ConnectCablesButtonTest_ConnectCablesButtonPressed()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange (ConnectCablesButtonPressed)
        uiController.DisplayMenu(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        // Swap functionality from ConnectCables button 
        uiController.IsCableQuizCompleted = true;

        var btnConnectCables = rootContainer.Q<Button>(ConnectCablesToBoxName);
        var btnConnectClick = new NavigationSubmitEvent() { target = btnConnectCables };

        // Act (ConnectCablesButtonPressed)
        btnConnectCables.SendEvent(btnConnectClick);
        yield return null;

        // Assert (ConnectCablesButtonPressed)
        Assert.IsFalse(isShowCableQuizEventInvoked);
        Assert.IsTrue(isConnectCablesButtonPressedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator TerminateCablesButtonTest_ShowTerminateQuiz()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        uiController.DisplayMenu(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        var btnTerminate = rootContainer.Q<Button>(TerminateCablesInBoxName);
        var btnTerminateClick = new NavigationSubmitEvent() { target = btnTerminate };

        // Ensure the TerminateCablesButton is interactable
        btnTerminate.SetEnabled(true);
        yield return null;

        // Act
        btnTerminate.SendEvent(btnTerminateClick);
        yield return null;

        // Assert
        Assert.IsFalse(isTerminateCablesButtonPressedEventInvoked);
        Assert.IsTrue(isShowTerminateQuizEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator TerminateCablesButtonTest_TerminateCablesButtonPressed()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        uiController.DisplayMenu(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        // Swap functionality from TerminateCables button 
        uiController.IsTerminateQuizCompleted = true;

        var btnTerminate = rootContainer.Q<Button>(TerminateCablesInBoxName);
        var btnTerminateClick = new NavigationSubmitEvent() { target = btnTerminate };

        // Ensure the TerminateCablesButton is interactable
        btnTerminate.SetEnabled(true);
        yield return null;

        // Act
        btnTerminate.SendEvent(btnTerminateClick);
        yield return null;

        // Assert
        Assert.IsFalse(isShowTerminateQuizEventInvoked);
        Assert.IsTrue(isTerminateCablesButtonPressedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator UpdateTerminateCompleteTasksNumberTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        uiController.DisplayMenu(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        var terminateCablesBtn = rootContainer.Q<Button>(TerminateCablesInBoxName);
        var terminateCablesTaskCountLabel = terminateCablesBtn.Q<Label>(TaskNumberStatusLabelName);

        // Act
        uiController.UpdateTerminateCompleteTasksNum(CompletedTerminateTasks);
        yield return null;

        // Assert
        Assert.AreEqual($"Tasks Done: {CompletedTerminateTasks}/0", terminateCablesTaskCountLabel.text);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator UpdateSupplyToBoxesCompleteTasksNumberTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        uiController.DisplayMenu(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        var connectCablesBtn = rootContainer.Q<Button>(ConnectCablesToBoxName);
        var connectCablesTaskCountLabel = connectCablesBtn.Q<Label>(TaskNumberStatusLabelName);

        // Act
        uiController.UpdateSupplyToBoxesCompleteTasksNum(CompletedSupplyToBoxesTasks);
        yield return null;

        // Assert
        Assert.AreEqual($"Tasks Done: {CompletedSupplyToBoxesTasks}/0", connectCablesTaskCountLabel.text);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ChangeTerminateCablesButtonTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        uiController.DisplayMenu(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        var terminateCablesBtn = rootContainer.Q<Button>(TerminateCablesInBoxName);
        var nextTaskElement = terminateCablesBtn.Q<VisualElement>(NextTaskName);
        var notAvailableElement = terminateCablesBtn.Q<VisualElement>(NotAvailableName);
        var inProgressElement = terminateCablesBtn.Q<VisualElement>(InProgressName);
        var completeElement = terminateCablesBtn.Q<VisualElement>(CompleteStatusName);

        // First Act (Set Terminate Cables Button to ON)
        uiController.SetTerminateCablesBtnState(true);
        yield return null;

        // First Assert
        Assert.IsTrue(terminateCablesBtn.enabledInHierarchy);

        // Second Act (Set In Progress Indicator)
        uiController.SetTerminateCablesToInProgress();
        yield return null;

        // Second Assert
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, nextTaskElement.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, notAvailableElement.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, completeElement.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, inProgressElement.style.display);

        // Third Act (Set Complete Indicator)
        uiController.SetTerminateCablesToComplete();
        yield return null;

        // Third Assert
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, nextTaskElement.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, notAvailableElement.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, inProgressElement.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, completeElement.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ChangeConnectCablesButtonTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        uiController.DisplayMenu(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        var connectCablesBtn = rootContainer.Q<Button>(ConnectCablesToBoxName);
        var nextTaskElement = connectCablesBtn.Q<VisualElement>(NextTaskName);
        var notAvailableElement = connectCablesBtn.Q<VisualElement>(NotAvailableName);
        var inProgressElement = connectCablesBtn.Q<VisualElement>(InProgressName);
        var completeElement = connectCablesBtn.Q<VisualElement>(CompleteStatusName);

        // First Act (Set In Progress Indicator)
        uiController.SetConnectCablesToInProgress();
        yield return null;

        // First Assert
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, nextTaskElement.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, notAvailableElement.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, completeElement.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, inProgressElement.style.display);

        // Second Act (Set Complete Indicator)
        uiController.SetConnectCablesToComplete();
        yield return null;

        // Second Assert
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, nextTaskElement.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, notAvailableElement.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, inProgressElement.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, completeElement.style.display);
    }

    private void VerifyInitialValues()
    {
        Assert.IsFalse(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);
        Assert.IsFalse(isShowTerminateQuizEventInvoked);
        Assert.IsFalse(isShowCableQuizEventInvoked);
        Assert.IsFalse(isCloseButtonPressedEventInvoked);
        Assert.IsFalse(isBackButtonPressedEventInvoked);
        Assert.IsFalse(isConnectCablesButtonPressedEventInvoked);
        Assert.IsFalse(isTerminateCablesButtonPressedEventInvoked);

        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }
}