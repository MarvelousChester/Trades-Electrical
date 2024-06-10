using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

public class ReminderDialogTests
{
    private GameObject objDialog;
    private ReminderDialogController uiController;
    private VisualElement rootContainer;

    private bool isDialogOpenedEventInvoked = false;
    private bool isDialogClosedEventInvoked = false;
    private bool isConfirmButtonPressedEventInvoked = false;

    private const string ConfirmButtonName = "BtnConfirm";

    [UnitySetUp]
    public IEnumerator Setup()
    {
        PanelSettings pannelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
        "Assets/UI Toolkit/Panel Settings.asset");
        VisualTreeAsset uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
        "Assets/UI Toolkit/Reminder Dialog/ReminderDialog.uxml");
        objDialog = new("Reminder Dialog Test");
        UIDocument uiDoc = objDialog.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = pannelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();

        uiController = objDialog.AddComponent<ReminderDialogController>();
        rootContainer = uiDoc.rootVisualElement;
        uiController.gameObject.SetActive(true);
        yield return null;

        isDialogOpenedEventInvoked = false;
        uiController.DialogOpened.AddListener(() => isDialogOpenedEventInvoked = true);

        isDialogClosedEventInvoked = false;
        uiController.DialogClosed.AddListener(() => isDialogClosedEventInvoked = true);

        isConfirmButtonPressedEventInvoked = false;
        uiController.ConfirmButtonPressed.AddListener(() => isConfirmButtonPressedEventInvoked = true);
    }

    [TearDown]
    public void TearDown()
    {
        isDialogOpenedEventInvoked = false;
        isDialogClosedEventInvoked = false;
        isConfirmButtonPressedEventInvoked = false;

        Object.Destroy(objDialog);
        objDialog = null;
        uiController = null;
        rootContainer = null;
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ShowAndHideDialogTest()
    {
        Assert.IsFalse(isDialogOpenedEventInvoked);
        Assert.IsFalse(isDialogClosedEventInvoked);

        //Show
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);
        Assert.IsTrue(isDialogOpenedEventInvoked);
        Assert.IsFalse(isDialogClosedEventInvoked);

        //Hide
        uiController.DisplayMenu(false);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        Assert.IsTrue(isDialogClosedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ButtonTest()
    {
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        Assert.IsFalse(isConfirmButtonPressedEventInvoked);

        Button btnConfirm = rootContainer.Q<Button>(ConfirmButtonName);

        var btnConfirmClick = new NavigationSubmitEvent() { target = btnConfirm };

        btnConfirm.SendEvent(btnConfirmClick);
        yield return null;
        Assert.IsTrue(isConfirmButtonPressedEventInvoked);
    }
}
