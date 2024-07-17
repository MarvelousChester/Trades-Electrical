using NUnit.Framework;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

public class SupplyCableSelectionMenuTests
{
    // Setup objects
    private GameObject objMenu;
    private SupplyCableSelectionMenuController controller;
    private VisualElement rootContainer;
    private VisualElement wiresContainer;
    private VisualElement cableRoutesContainer;
    private Label backBtnLabel;

    // Event listeners
    private bool isMenuOpenedEventInvoked = false;
    private bool isMenuClosedEventInvoked = false;
    private bool isCloseButtonPressedEventInvoked = false;
    private bool isBackButtonPressedEventInvoked = false;
    private Task selectedTask = Task.None;
    private MountableName selectedRoute = MountableName.None;
    private ConfirmSelectionInfo? currentConfirmSelectionInfo = null;

    // Button names
    private const string BackButtonName = "BtnBack";
    private const string CloseButtonName = "BtnClose";
    private const string BtnFanToGangAName = "BtnFanToGangA";
    private const string Btn142RomexName = "Btn142Romex";
    private const string BtnFanBoxToGangBoxTab = "BtnFanBoxToGangBox";

    // Container names
    private const string WiresContainerName = "WireToSelect";
    private const string CableRoutesContainerName = "CableRoutesToSelect";
    private const string BackButtonContainerName = "BackBtnContainer";

    // Utility variables
    private const string RunSupplyCableName = "Run Supply Cable";
    private const string SelectSupplyCableName = "Select Supply Cable";
    private const string BodyCableRoutesFanBoxToGangBox = "BodyCableRoutesFanBoxToGangBox";

    [UnitySetUp]
    [Category("BuildServer")]
    public IEnumerator Setup()
    {
        // Setup main panel and visual tree asset
        PanelSettings pannelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        VisualTreeAsset uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/Supply Cable Selection/ConnectSupplyCableMenu.uxml");

        // Setup UI Doc
        objMenu = new("Supply Cable Selection Menu Tests");
        UIDocument uiDoc = objMenu.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = pannelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();

        // Setup and enable controller
        controller = objMenu.AddComponent<SupplyCableSelectionMenuController>();
        rootContainer = uiDoc.rootVisualElement;
        controller.gameObject.SetActive(true);
        yield return null;

        // Fetch the back button label
        backBtnLabel = rootContainer.Q<VisualElement>(BackButtonContainerName).Q<Label>();

        // Fetch the two main content containers
        wiresContainer = rootContainer.Q<VisualElement>(WiresContainerName);
        cableRoutesContainer = rootContainer.Q<VisualElement>(CableRoutesContainerName);

        // Setup event listeners
        isMenuOpenedEventInvoked = false;
        controller.MenuOpened.AddListener(() => isMenuOpenedEventInvoked = true);

        isMenuClosedEventInvoked = false;
        controller.MenuClosed.AddListener(() => isMenuClosedEventInvoked = true);

        isCloseButtonPressedEventInvoked = false;
        controller.CloseButtonPressed.AddListener(() => isCloseButtonPressedEventInvoked = true);

        isBackButtonPressedEventInvoked = false;
        controller.BackButtonPressed.AddListener(() => isBackButtonPressedEventInvoked = true);

        selectedTask = Task.None;
        controller.TaskSelected.AddListener((newTask) => selectedTask = newTask);

        selectedRoute = MountableName.None;
        controller.RouteSelected.AddListener((route) => selectedRoute = route);

        currentConfirmSelectionInfo = null;
        controller.ConfirmInfoChanged.AddListener((cfi) => currentConfirmSelectionInfo = cfi);
    }

    [TearDown]
    public void TearDown()
    {
        // Reset event listeners
        isMenuOpenedEventInvoked = false;
        isMenuClosedEventInvoked = false;
        isCloseButtonPressedEventInvoked = false;
        isBackButtonPressedEventInvoked = false;
        selectedRoute = MountableName.None;
        selectedTask = Task.None;
        currentConfirmSelectionInfo = null;

        // Destroy all setup objects
        Object.Destroy(objMenu);
        objMenu = null;
        controller = null;
        rootContainer = null;
        wiresContainer = null;
        cableRoutesContainer = null;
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
    public IEnumerator ShowMenuFromPreviousTaskTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        Task previousTask = Task.ConnectFanBoxToGangBox;
        TemplateContainer body = rootContainer.Q<TemplateContainer>(BodyCableRoutesFanBoxToGangBox);

        // Act
        controller.DisplayMenu(previousTask);
        yield return null;

        // Assert
        Assert.AreEqual(previousTask, selectedTask);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, cableRoutesContainer.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, body.style.display);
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
    public IEnumerator OpenDefaultTabTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange

        // Fetch the tab button
        Button tabButton = rootContainer.Q<Button>(BtnFanBoxToGangBoxTab);
        var tabButtonClick = new NavigationSubmitEvent() { target = tabButton };

        // Fetch the template container (body)
        TemplateContainer body = rootContainer.Q<TemplateContainer>(BodyCableRoutesFanBoxToGangBox);

        // Act
        tabButton.SendEvent(tabButtonClick);
        yield return null;

        // Assert
        Assert.AreEqual(Task.ConnectFanBoxToGangBox, selectedTask);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, wiresContainer.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, body.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator SelectCableFromRunSupplyCableMenuTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange

        // Open the default tab
        Button tabButton = rootContainer.Q<Button>(BtnFanBoxToGangBoxTab);
        var tabButtonClick = new NavigationSubmitEvent() { target = tabButton };
        tabButton.SendEvent(tabButtonClick);
        yield return null;

        // Fetch the specific cable button and assign a click event
        Button cableButton = rootContainer.Q<Button>(Btn142RomexName);
        var cableButtonClick = new NavigationSubmitEvent() { target = cableButton };

        // Act
        cableButton.SendEvent(cableButtonClick);
        yield return null;

        // Assert
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, wiresContainer.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, cableRoutesContainer.style.display);
        Assert.AreEqual(SelectSupplyCableName, backBtnLabel.text);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator SelectRouteFromSelectSupplyCableMenuTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange

        ConfirmSelectionInfo expectedConfirmSelectionInfo = new()
        {
            MainLabelText = "OPTION A",
            SecondaryLabelText = "Preview Supply Cable ~ Fan Box & Gang Box",
            IsPreviewing = true
        };

        // Open main menu
        controller.DisplayMenu(true);
        yield return null;

        // Ensure root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        // Fetch the specific route button and assign a click event
        Button routeButton = rootContainer.Q<Button>(BtnFanToGangAName);
        var routeButtonClick = new NavigationSubmitEvent() { target = routeButton };

        // Act
        routeButton.SendEvent(routeButtonClick);
        yield return null;

        // Assert
        Assert.AreEqual(MountableName.FanToGangA, selectedRoute);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
        Assert.AreEqual(expectedConfirmSelectionInfo.MainLabelText, currentConfirmSelectionInfo.Value.MainLabelText);
        Assert.AreEqual(expectedConfirmSelectionInfo.SecondaryLabelText, currentConfirmSelectionInfo.Value.SecondaryLabelText);
        Assert.AreEqual(expectedConfirmSelectionInfo.IsPreviewing, currentConfirmSelectionInfo.Value.IsPreviewing);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator BackButtonClickTest_RunSupplyCableMenu()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange

        // Open main menu
        controller.DisplayMenu(true);
        yield return null;

        // Ensure root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        // Fetch the back button
        Button backButton = rootContainer.Q<Button>(BackButtonName);
        var backButtonClick = new NavigationSubmitEvent() { target = backButton };

        // Act
        backButton.SendEvent(backButtonClick);
        yield return null;

        // Assert
        Assert.IsTrue(isBackButtonPressedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator BackButtonClickTest_SelectSupplyCableMenu()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange

        // Open main menu
        controller.DisplayMenu(true);
        yield return null;

        // Ensure root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        // Open the default tab
        Button tabButton = rootContainer.Q<Button>(BtnFanBoxToGangBoxTab);
        var tabButtonClick = new NavigationSubmitEvent() { target = tabButton };
        tabButton.SendEvent(tabButtonClick);
        yield return null;

        // Select a cable to open the "Select Supply Cable" menu
        Button cableButton = rootContainer.Q<Button>(Btn142RomexName);
        var cableButtonClick = new NavigationSubmitEvent() { target = cableButton };
        cableButton.SendEvent(cableButtonClick);
        yield return null;

        // Fetch the back button
        Button backButton = rootContainer.Q<Button>(BackButtonName);
        var backButtonClick = new NavigationSubmitEvent() { target = backButton };

        // Act
        backButton.SendEvent(backButtonClick);
        yield return null;

        // Assert
        Assert.IsFalse(isBackButtonPressedEventInvoked);
        Assert.AreEqual(RunSupplyCableName, backBtnLabel.text);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, wiresContainer.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, cableRoutesContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator CloseButtonClickTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange

        // Open main menu
        controller.DisplayMenu(true);
        yield return null;

        // Ensure root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);

        // Fetch the close button
        Button closeButton = rootContainer.Q<Button>(CloseButtonName);
        var closeButtonClick = new NavigationSubmitEvent() { target = closeButton };

        // Act
        closeButton.SendEvent(closeButtonClick);
        yield return null;

        // Assert
        Assert.IsTrue(isMenuClosedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
    }

    private void VerifyInitialValues()
    {
        // Verify initial event listeners
        Assert.IsFalse(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);
        Assert.IsFalse(isBackButtonPressedEventInvoked);
        Assert.IsFalse(isCloseButtonPressedEventInvoked);
        Assert.AreEqual(Task.None, selectedTask);
        Assert.AreEqual(MountableName.None, selectedRoute);
        Assert.AreEqual(null, currentConfirmSelectionInfo);

        // Verify initial container display states
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, wiresContainer.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, cableRoutesContainer.style.display);
    }
}