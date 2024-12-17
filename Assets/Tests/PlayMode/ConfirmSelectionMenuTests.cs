using NUnit.Framework;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

public class ConfirmSelectionMenuTests
{
    private GameObject objMenu;
    private ConfirmSelectionMenuController uiController;
    private VisualElement rootContainer;

    private bool isMenuOpenedEventInvoked = false;
    private bool isMenuClosedEventInvoked = false;
    private bool isInstallRedoButtonPressedEventInvoked = false;
    private bool isInstallConfirmButtonPressedEventInvoked = false;
    private bool isPreviewRedoButtonPressedEventInvoked = false;
    private bool isPreviewConfirmButtonPressedEventInvoked = false;

    private const string ConfirmButtonName = "BtnConfirm";
    private const string RedoButtonName = "BtnRedo";
    private const string QMarkName = "QMark";
    private const string EyeName = "Eye";
    private const string MainLabelName = "MainLabel";
    private const string SecondaryLabelName = "SecondaryLabel";

    private const string InstallMainLabelText = "Is this...";
    private const string PreviewMainLabelText = "OPTION A";
    private const string PreviewSecondaryLabelText = "Preview...";
    private const string InstallSecondaryLabelText = "Install Gang Box";


    [UnitySetUp]
    [Category("BuildServer")]
    public IEnumerator Setup()
    {
        PanelSettings panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        VisualTreeAsset uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/Dialogs/ConfirmDialog.uxml");

        if (panelSettings == null) { throw new System.ArgumentNullException(nameof(panelSettings)); }

        if (uxmlTemplate == null) { throw new System.ArgumentNullException(nameof(uxmlTemplate)); }

        objMenu = new("Confirm Selection Menu Test");
        UIDocument uiDoc = objMenu.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = panelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();

        uiController = objMenu.AddComponent<ConfirmSelectionMenuController>();
        rootContainer = uiDoc.rootVisualElement;
        uiController.gameObject.SetActive(true);
        yield return null;

        isMenuOpenedEventInvoked = false;
        uiController.MenuOpened.AddListener(() => isMenuOpenedEventInvoked = true);

        isMenuClosedEventInvoked = false;
        uiController.MenuClosed.AddListener(() => isMenuClosedEventInvoked = true);

        isInstallRedoButtonPressedEventInvoked = false;
        uiController.InstallRedoButtonPressed.AddListener(() => isInstallRedoButtonPressedEventInvoked = true);

        isInstallConfirmButtonPressedEventInvoked = false;
        uiController.InstallConfirmButtonPressed.AddListener(() => isInstallConfirmButtonPressedEventInvoked = true);

        isPreviewRedoButtonPressedEventInvoked = false;
        uiController.PreviewRedoButtonPressed.AddListener(() => isPreviewRedoButtonPressedEventInvoked = true);

        isPreviewConfirmButtonPressedEventInvoked = false;
        uiController.PreviewConfirmButtonPressed.AddListener(() => isPreviewConfirmButtonPressedEventInvoked = true);
    }

    [TearDown]
    public void TearDown()
    {
        isMenuOpenedEventInvoked = false;
        isMenuClosedEventInvoked = false;
        isInstallRedoButtonPressedEventInvoked = false;
        isInstallConfirmButtonPressedEventInvoked = false;
        isPreviewRedoButtonPressedEventInvoked = false;
        isPreviewConfirmButtonPressedEventInvoked = false;

        Object.Destroy(objMenu);
        objMenu = null;
        uiController = null;
        rootContainer = null;
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ShowAndHideMenuTest()
    {
        // Pre-check
        AssertInitialValues();

        //Show
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        Assert.IsTrue(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);

        //Hide
        uiController.DisplayMenu(false);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        Assert.IsTrue(isMenuClosedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator BaseButtonTest()
    {
        // Pre-check
        AssertInitialValues();

        // Arrange
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);

        Button btnInstallRedo = rootContainer.Q<Button>(RedoButtonName);
        Button btnInstallConfirm = rootContainer.Q<Button>(ConfirmButtonName);
        var btnInstallRedoClick = new NavigationSubmitEvent() { target = btnInstallRedo };
        var btnInstallConfirmClick = new NavigationSubmitEvent() { target = btnInstallConfirm };

        // Act
        btnInstallRedo.SendEvent(btnInstallRedoClick);
        btnInstallConfirm.SendEvent(btnInstallConfirmClick);

        yield return null;

        // Assert
        Assert.IsFalse(isInstallRedoButtonPressedEventInvoked);
        Assert.IsFalse(isPreviewRedoButtonPressedEventInvoked);
        Assert.IsFalse(isInstallConfirmButtonPressedEventInvoked);
        Assert.IsFalse(isPreviewConfirmButtonPressedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator InstallButtonsTest()
    {
        // Pre-check
        AssertInitialValues();

        // Arrange
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);

        VisualElement qMark = rootContainer.Q<VisualElement>(QMarkName);
        Button btnInstallRedo = rootContainer.Q<Button>(RedoButtonName);
        Button btnInstallConfirm = rootContainer.Q<Button>(ConfirmButtonName);
        VisualElement eye = rootContainer.Q<VisualElement>(EyeName);
        var btnInstallRedoClick = new NavigationSubmitEvent() { target = btnInstallRedo };
        var btnInstallConfirmClick = new NavigationSubmitEvent() { target = btnInstallConfirm };

        Label mainLabel = rootContainer.Q<Label>(MainLabelName);
        Label secondaryLabel = rootContainer.Q<Label>(SecondaryLabelName);

        Assert.AreNotEqual(InstallMainLabelText, mainLabel.text);
        Assert.AreNotEqual(InstallSecondaryLabelText, secondaryLabel.text);

        // Send a message to the UI Controller indicating a state change
        ConfirmSelectionInfo cfi = new()
        {
            MainLabelText = InstallMainLabelText,
            SecondaryLabelText = InstallSecondaryLabelText,
            IsPreviewing = false
        };

        uiController.HandleConfirmSelectionInfoChange(cfi);
        yield return null;

        // Act
        btnInstallRedo.SendEvent(btnInstallRedoClick);
        btnInstallConfirm.SendEvent(btnInstallConfirmClick);

        // Assert
        Assert.AreEqual(InstallMainLabelText, mainLabel.text);
        Assert.AreEqual(InstallSecondaryLabelText, secondaryLabel.text);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, qMark.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, eye.style.display);
        Assert.IsTrue(isInstallConfirmButtonPressedEventInvoked);
        Assert.IsTrue(isInstallRedoButtonPressedEventInvoked);
        Assert.IsFalse(isPreviewConfirmButtonPressedEventInvoked);
        Assert.IsFalse(isPreviewRedoButtonPressedEventInvoked);
    }

    [UnityTest]
    public IEnumerator PreviewButtonsTest()
    {
        // Pre-check
        AssertInitialValues();

        // Arrange
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);

        VisualElement qMark = rootContainer.Q<VisualElement>(QMarkName);
        Button btnPreviewRedo = rootContainer.Q<Button>(RedoButtonName);
        Button btnPreviewConfirm = rootContainer.Q<Button>(ConfirmButtonName);
        VisualElement eye = rootContainer.Q<VisualElement>(EyeName);
        var btnPreviewRedoClick = new NavigationSubmitEvent() { target = btnPreviewRedo };
        var btnPreviewConfirmClick = new NavigationSubmitEvent() { target = btnPreviewConfirm };

        Label mainLabel = rootContainer.Q<Label>(MainLabelName);
        Label secondaryLabel = rootContainer.Q<Label>(SecondaryLabelName);

        Assert.AreNotEqual(PreviewMainLabelText, mainLabel.text);
        Assert.AreNotEqual(PreviewSecondaryLabelText, secondaryLabel.text);

        // Send a message to the UI Controller indicating a state change
        ConfirmSelectionInfo installCFI = new()
        {
            MainLabelText = InstallMainLabelText,
            SecondaryLabelText = InstallSecondaryLabelText,
            IsPreviewing = false
        };

        uiController.HandleConfirmSelectionInfoChange(installCFI);
        yield return null;

        // Simulate switching from Mounting/Installing Boxes to Previewing Cables:
        // This is to confirm that the controller is able to transition from past functionality/information
        // to newer.
        ConfirmSelectionInfo previewCFI = new()
        {
            MainLabelText = PreviewMainLabelText,
            SecondaryLabelText = PreviewSecondaryLabelText,
            IsPreviewing = true
        };

        uiController.HandleConfirmSelectionInfoChange(previewCFI);
        yield return null;

        // Act
        btnPreviewRedo.SendEvent(btnPreviewRedoClick);
        btnPreviewConfirm.SendEvent(btnPreviewConfirmClick);

        // Assert
        Assert.AreEqual(PreviewMainLabelText, mainLabel.text);
        Assert.AreEqual(PreviewSecondaryLabelText, secondaryLabel.text);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, qMark.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, eye.style.display);
        Assert.IsFalse(isInstallConfirmButtonPressedEventInvoked);
        Assert.IsFalse(isInstallRedoButtonPressedEventInvoked);
        Assert.IsTrue(isPreviewConfirmButtonPressedEventInvoked);
        Assert.IsTrue(isPreviewRedoButtonPressedEventInvoked);
    }

    private void AssertInitialValues()
    {
        Assert.IsFalse(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);
        Assert.IsFalse(isInstallRedoButtonPressedEventInvoked);
        Assert.IsFalse(isPreviewRedoButtonPressedEventInvoked);
        Assert.IsFalse(isInstallConfirmButtonPressedEventInvoked);
        Assert.IsFalse(isPreviewConfirmButtonPressedEventInvoked);
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
    }
}
