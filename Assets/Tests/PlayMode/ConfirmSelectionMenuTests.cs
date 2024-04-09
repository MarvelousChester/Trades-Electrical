using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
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
    private bool isQMarkButtonPressedEventInvoked = false;
    private bool isRedoButtonPressedEventInvoked = false;
    private bool isConfirmButtonPressedEventInvoked = false;

    private const string ConfirmButtonName = "BtnConfirm";
    private const string RedoButtonName = "BtnRedo";
    private const string QMarkButtonName = "BtnQMark";



    [UnitySetUp]
    public IEnumerator Setup()
    {
        PanelSettings pannelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
    "Assets/UI Toolkit/Panel Settings.asset");
        VisualTreeAsset uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/Redo And Confirm/ConfirmDialog.uxml");
        objMenu = new("Confirm Selection Menu Test");
        UIDocument uiDoc = objMenu.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = pannelSettings;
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

        isQMarkButtonPressedEventInvoked = false;
        uiController.QMarkButtonPressed.AddListener(() => isQMarkButtonPressedEventInvoked = true);

        isRedoButtonPressedEventInvoked = false;
        uiController.RedoButtonPressed.AddListener(() => isRedoButtonPressedEventInvoked = true);

        isConfirmButtonPressedEventInvoked = false;
        uiController.ConfirmButtonPressed.AddListener(() => isConfirmButtonPressedEventInvoked = true);
    }

    [TearDown]
    public void TearDown()
    {
        isMenuOpenedEventInvoked = false;
        isMenuClosedEventInvoked = false;
        isQMarkButtonPressedEventInvoked = false;
        isRedoButtonPressedEventInvoked = false;
        isConfirmButtonPressedEventInvoked = false;

        Object.Destroy(objMenu);
        objMenu = null;
        uiController = null;
        rootContainer = null;
    }

    [UnityTest]
    public IEnumerator ShowAndHideMenuTest()
    {
        Assert.IsFalse(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);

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
    public IEnumerator ButtonTest()
    {
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        Assert.IsFalse(isQMarkButtonPressedEventInvoked);
        Assert.IsFalse(isRedoButtonPressedEventInvoked);
        Assert.IsFalse(isConfirmButtonPressedEventInvoked);

        Button btnQMark = rootContainer.Q<Button>(QMarkButtonName);
        Button btnRedo = rootContainer.Q<Button>(RedoButtonName);
        Button btnConfirm = rootContainer.Q<Button>(ConfirmButtonName);
        var btnQMarkClick = new NavigationSubmitEvent() { target = btnQMark };
        var btnRedoClick = new NavigationSubmitEvent() { target = btnRedo };
        var btnConfirmClick = new NavigationSubmitEvent() { target = btnConfirm };

        btnQMark.SendEvent(btnQMarkClick);
        btnRedo.SendEvent(btnRedoClick);
        btnConfirm.SendEvent(btnConfirmClick);
        yield return null;
        Assert.IsTrue(isQMarkButtonPressedEventInvoked);
        Assert.IsTrue(isRedoButtonPressedEventInvoked);
        Assert.IsTrue(isConfirmButtonPressedEventInvoked);
    }
}
