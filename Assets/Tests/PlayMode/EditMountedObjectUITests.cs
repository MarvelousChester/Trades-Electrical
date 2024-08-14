using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

/// <summary>
///     Provides a test suite for the EditMountedObjectUI class, ensuring its UI and functionality work as
///     expected.
/// </summary>
public class EditMountedObjectUITests
{
    // Setup objects
    private GameObject uiGameObj;
    private EditMountedObjectUI uiController;
    private VisualElement rootElement;

    // Event listeners
    private bool isDialogOpenedEventInvoked = false;
    private bool isDialogClosedEventInvoked = false;
    private bool isMoveButtonPressedEventInvoked = false;
    private bool isReplaceButtonPressedEventInvoked = false;
    private bool isCancelButtonPressedEventInvoked = false;

    // Utility variables to find elements
    private const string MoveButtonName = "BtnMove";
    private const string ReplaceButtonName = "BtnReplace";
    private const string CancelButtonName = "BtnCancel";

    // Utility variables for tests
    private const string ExpectedCancelText = "Cancel";
    private const string ReplaceText = "Replace ...";
    private const string MoveText = "Move ...";

    [UnitySetUp]
    [Category("BuildServer")]
    public IEnumerator BeforeTest()
    {
        // Setup panel settings and visual tree asset
        var panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        var uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/EditMountedObjectDialog.uxml");

        // Setup UI document
        uiGameObj = new GameObject("Edit Mounted Object Dialog");
        var uiDoc = uiGameObj.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = panelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();
        rootElement = uiDoc.rootVisualElement;

        // Setup UI controller
        uiController = uiGameObj.AddComponent<EditMountedObjectUI>();
        uiController.gameObject.SetActive(true);
        yield return null;

        // Event listeners
        isDialogOpenedEventInvoked = false;
        uiController.DialogOpened.AddListener(() => isDialogOpenedEventInvoked = true);

        isDialogClosedEventInvoked = false;
        uiController.DialogClosed.AddListener(() => isDialogClosedEventInvoked = true);

        isMoveButtonPressedEventInvoked = false;
        uiController.MoveButtonPressed.AddListener(() => isMoveButtonPressedEventInvoked = true);

        isReplaceButtonPressedEventInvoked = false;
        uiController.ReplaceButtonPressed.AddListener(() => isReplaceButtonPressedEventInvoked = true);

        isCancelButtonPressedEventInvoked = false;
        uiController.CancelButtonPressed.AddListener(() => isCancelButtonPressedEventInvoked = true);
    }

    [TearDown]
    [Category("BuildServer")]
    public void AfterTest()
    {
        isDialogOpenedEventInvoked = false;
        isDialogClosedEventInvoked = false;
        isMoveButtonPressedEventInvoked = false;
        isReplaceButtonPressedEventInvoked = false;
        isCancelButtonPressedEventInvoked = false;

        Object.Destroy(uiGameObj);
        uiController = null;
        rootElement = null;
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ShowAndHideDialogTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Show Act
        uiController.Display(true);
        yield return null;

        // Show Assert
        Assert.IsTrue(isDialogOpenedEventInvoked);
        Assert.IsFalse(isDialogClosedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootElement.style.display);

        // Hide Act
        uiController.Display(false);
        yield return null;

        // Hide Assert
        Assert.IsTrue(isDialogClosedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootElement.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ClickButtonTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        uiController.Display(true);
        yield return null;

        // Ensure the root container is visible and expected flags haven't changed
        Assert.IsFalse(isMoveButtonPressedEventInvoked);
        Assert.IsFalse(isReplaceButtonPressedEventInvoked);
        Assert.IsFalse(isCancelButtonPressedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootElement.style.display);

        var btnMove = rootElement.Q<Button>(MoveButtonName);
        var btnReplace = rootElement.Q<Button>(ReplaceButtonName);
        var btnCancel = rootElement.Q<Button>(CancelButtonName);

        var btnMoveClick = new NavigationSubmitEvent() { target = btnMove };
        var btnReplaceClick = new NavigationSubmitEvent() { target = btnReplace };
        var btnCancelClick = new NavigationSubmitEvent() { target = btnCancel };

        // Act
        btnMove.SendEvent(btnMoveClick);
        btnReplace.SendEvent(btnReplaceClick);
        btnCancel.SendEvent(btnCancelClick);
        yield return null;

        // Assert
        Assert.IsTrue(isMoveButtonPressedEventInvoked);
        Assert.IsTrue(isReplaceButtonPressedEventInvoked);
        Assert.IsTrue(isCancelButtonPressedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator SetButtonTextTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        uiController.Display(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootElement.style.display);

        var btnMove = rootElement.Q<Button>(MoveButtonName);
        var btnReplace = rootElement.Q<Button>(ReplaceButtonName);
        var btnCancel = rootElement.Q<Button>(CancelButtonName);

        var moveBtnLabel = btnMove.Q<Label>();
        var replaceBtnLabel = btnReplace.Q<Label>();
        var cancelBtnLabel = btnCancel.Q<Label>();

        // Act
        uiController.SetMoveButtonText(MoveText);
        uiController.SetReplaceButtonText(ReplaceText);
        yield return null;

        // Assert
        Assert.AreEqual(MoveText, moveBtnLabel.text);
        Assert.AreEqual(ReplaceText, replaceBtnLabel.text);
        Assert.AreEqual(ExpectedCancelText, cancelBtnLabel.text);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator SetButtonEnabledStateTest()
    {
        // Pre-arrange check
        VerifyInitialValues();

        // Arrange
        uiController.Display(true);
        yield return null;

        // Ensure the root container is visible
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootElement.style.display);

        var btnMove = rootElement.Q<Button>(MoveButtonName);
        var btnReplace = rootElement.Q<Button>(ReplaceButtonName);
        var btnCancel = rootElement.Q<Button>(CancelButtonName);

        // Act (Deactivate)
        uiController.SetEnabledMoveButton(false);
        uiController.SetEnabledReplaceButton(false);
        uiController.SetEnabledCancelButton(false);
        yield return null;

        // Assert (Deactivate)
        Assert.IsFalse(btnMove.enabledInHierarchy);
        Assert.IsFalse(btnReplace.enabledInHierarchy);
        Assert.IsFalse(btnCancel.enabledInHierarchy);

        // Act (Activate)
        uiController.SetEnabledMoveButton(true);
        uiController.SetEnabledReplaceButton(true);
        uiController.SetEnabledCancelButton(true);
        yield return null;

        // Assert (Activate)
        Assert.IsTrue(btnMove.enabledInHierarchy);
        Assert.IsTrue(btnReplace.enabledInHierarchy);
        Assert.IsTrue(btnCancel.enabledInHierarchy);
    }

    private void VerifyInitialValues()
    {
        Assert.IsFalse(isDialogOpenedEventInvoked);
        Assert.IsFalse(isDialogClosedEventInvoked);
        Assert.IsFalse(isMoveButtonPressedEventInvoked);
        Assert.IsFalse(isReplaceButtonPressedEventInvoked);
        Assert.IsFalse(isCancelButtonPressedEventInvoked);

        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootElement.style.display);
    }
}