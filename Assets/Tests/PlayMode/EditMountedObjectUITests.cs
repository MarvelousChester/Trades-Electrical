using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

public class EditMountedObjectUITests
{
    private const string MoveButtonName = "BtnMove";
    private const string ReplaceButtonName = "BtnReplace";

    private GameObject uiGameObj;
    private EditMountedObjectUI uiController;
    private VisualElement rootElement;

    private bool isDialogOpenedEventInvoked = false;
    private bool isDialogClosedEventInvoked = false;
    private bool isMoveButtonPressedEventInvoked = false;
    private bool isReplaceButtonPressedEventInvoked = false;

    [UnitySetUp]
    public IEnumerator BeforeTest()
    {
        PanelSettings pannelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        VisualTreeAsset uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/EditMountedObjectDialog.uxml");

        uiGameObj = new("Edit Mounted Object Dialog");
        UIDocument uiDoc = uiGameObj.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = pannelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();
        rootElement = uiDoc.rootVisualElement;

        uiController = uiGameObj.AddComponent<EditMountedObjectUI>();
        uiController.gameObject.SetActive(true);
        yield return null;

        isDialogOpenedEventInvoked = false;
        uiController.DialogOpened.AddListener(() => isDialogOpenedEventInvoked = true);

        isDialogClosedEventInvoked = false;
        uiController.DialogClosed.AddListener(() => isDialogClosedEventInvoked = true);

        isMoveButtonPressedEventInvoked = false;
        uiController.MoveButtonPressed.AddListener(() => isMoveButtonPressedEventInvoked = true);

        isReplaceButtonPressedEventInvoked = false;
        uiController.ReplaceButtonPressed.AddListener(() => isReplaceButtonPressedEventInvoked = true);
    }

    [TearDown]
    public void AfterTest()
    {
        isDialogOpenedEventInvoked= false;
        isDialogClosedEventInvoked = false;
        isMoveButtonPressedEventInvoked = false;
        isReplaceButtonPressedEventInvoked = false;

        Object.Destroy(uiGameObj);
        uiController = null;
        rootElement = null;
    }

    [UnityTest]
    public IEnumerator ShowAndHideDialogTest()
    {
        Assert.IsFalse(isDialogOpenedEventInvoked);
        Assert.IsFalse(isDialogClosedEventInvoked);

        // Show
        uiController.Display(true);
        yield return null;
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootElement.style.display);
        Assert.IsTrue(isDialogOpenedEventInvoked);
        Assert.IsFalse(isDialogClosedEventInvoked);

        // Hide
        uiController.Display(false);
        yield return null;
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootElement.style.display);
        Assert.IsTrue(isDialogClosedEventInvoked);
    }

    [UnityTest]
    public IEnumerator ButtonTest()
    {
        uiController.Display(true);
        yield return null;
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootElement.style.display);
        Assert.IsFalse(isMoveButtonPressedEventInvoked);
        Assert.IsFalse(isReplaceButtonPressedEventInvoked);

        Button btnMove = rootElement.Q<Button>(MoveButtonName);
        Button btnReplace = rootElement.Q<Button>(ReplaceButtonName);
        var btnMoveClick = new NavigationSubmitEvent() { target = btnMove };
        var btnReplaceClick = new NavigationSubmitEvent() { target = btnReplace };

        btnMove.SendEvent(btnMoveClick);
        btnReplace.SendEvent(btnReplaceClick);
        yield return null;
        Assert.IsTrue(isMoveButtonPressedEventInvoked);
        Assert.IsTrue(isReplaceButtonPressedEventInvoked);
    }
}
