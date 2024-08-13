using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

/// <summary>
///     Provides a test suite for the TerminateWiresMenuController class, ensuring its UI and functionality work as
///     expected.
/// </summary>
public class TerminateWiresMenuTests
{
    // Setup objects
    private GameObject objMenu;
    private TerminateWiresMenuController controller;
    private VisualElement rootContainer;

    // Event listeners
    private bool isMenuOpenedEventInvoked;
    private bool isMenuClosedEventInvoked;
    private bool isCloseButtonPressedEventInvoked;
    private bool isBackButtonPressedEventInvoked;
    private Task currentTask;

    private const string BackButtonName = "BtnBack";
    private const string CloseButtonName = "BtnClose";
    private const string BtnLightBoxName = "BtnLightBox";
    private const string TaskCountLabelName = "TaskCount";
    private const string NotAvailableLabelName = "LabelStatusNotAvailable";
    private const string CompleteLabelName = "LabelStatusComplete";

    private int maxWireOptions;

    [UnitySetUp]
    [Category("BuildServer")]
    public IEnumerator Setup()
    {
        // Setup main panel and visual tree asset
        var panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        var uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/Terminate Cables Menu.uxml");

        // Setup UI Doc
        objMenu = new("Terminate Wires Menu Tests");
        var uiDoc = objMenu.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = panelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();

        // Controller setup
        controller = objMenu.AddComponent<TerminateWiresMenuController>();
        rootContainer = uiDoc.rootVisualElement;
        controller.gameObject.SetActive(true);
        yield return null;

        // One-time fetch
        maxWireOptions = TerminateWiresMenuController.GetMaxWireOptions();

        // Event listeners
        isMenuOpenedEventInvoked = false;
        controller.MenuOpened.AddListener(() => isMenuOpenedEventInvoked = true);

        isMenuClosedEventInvoked = false;
        controller.MenuClosed.AddListener(() => isMenuClosedEventInvoked = true);

        isCloseButtonPressedEventInvoked = false;
        controller.CloseButtonPressed.AddListener(() => isCloseButtonPressedEventInvoked = true);

        isBackButtonPressedEventInvoked = false;
        controller.BackButtonPressed.AddListener(() => isBackButtonPressedEventInvoked = true);

        currentTask = Task.None;
        controller.TerminateTaskSelected.AddListener((task) => currentTask = task);
    }

    [TearDown]
    public void TearDown()
    {
        isMenuOpenedEventInvoked = false;
        isMenuClosedEventInvoked = false;
        isBackButtonPressedEventInvoked = false;
        isCloseButtonPressedEventInvoked = false;
        currentTask = Task.None;

        Object.Destroy(objMenu);
        objMenu = null;
        controller = null;
        rootContainer = null;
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

    /*
     * TODO: Uncomment the two following test cases when item option buttons have functionality implemented
     * Please refer to the foreach block in line 112 of the 'TerminatesWiresMenuController.cs' file
     * [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ClickItemOptionTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        controller.DisplayMenu(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        var itemOptionButton = rootContainer.Q<Button>(BtnLightBoxName);
        var itemOptionClickEvent = new NavigationSubmitEvent
        {
            target = itemOptionButton
        };

        // Act
        itemOptionButton.SendEvent(itemOptionClickEvent);
        yield return null;

        // Assert
        Assert.IsTrue(isMenuClosedEventInvoked);
        Assert.AreEqual(Task.TerminateLightBox, currentTask);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }*/

    /*[UnityTest]
    [Category("BuildServer")]
    public IEnumerator CompleteSubTasksTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        var countCompletedTasks = 0;

        controller.DisplayMenu(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        // Fetch the necessary fields
        var itemOptionButton = rootContainer.Q<Button>(BtnLightBoxName);
        var taskCountLabel = itemOptionButton.Q<Label>(TaskCountLabelName);
        var notAvailableLabel = itemOptionButton.Q<Label>(NotAvailableLabelName);
        var completeLabel = itemOptionButton.Q<Label>(CompleteLabelName);

        // First Act (Task Count Label Change)
        controller.OnSubTaskCompletion(Task.TerminateLightBox);
        countCompletedTasks++;
        yield return null;

        // First Assert
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, notAvailableLabel.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, completeLabel.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, taskCountLabel.style.display);
        Assert.AreEqual($"{countCompletedTasks} of {maxWireOptions} complete", taskCountLabel.text);

        // Last Act (Complete All Sub Tasks)
        while (countCompletedTasks < maxWireOptions)
        {
            controller.OnSubTaskCompletion(Task.TerminateLightBox);
            countCompletedTasks++;
            yield return null;
        }

        // Last Assert
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, taskCountLabel.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, notAvailableLabel.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, completeLabel.style.display);
    }*/

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator BackButtonTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        var backButton = rootContainer.Q<Button>(BackButtonName);
        var backButtonClick = new NavigationSubmitEvent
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
        var closeButtonClick = new NavigationSubmitEvent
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

    private void VerifyInitialValues()
    {
        Assert.IsFalse(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);
        Assert.IsFalse(isBackButtonPressedEventInvoked);
        Assert.IsFalse(isCloseButtonPressedEventInvoked);
        Assert.AreEqual(Task.None, currentTask);

        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }
}