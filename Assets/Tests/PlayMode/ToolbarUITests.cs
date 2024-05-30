using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

public class ToolbarUITests
{
    private GameObject uiGameObj;
    private ToolbarUI uiController;
    private VisualElement rootElement;
    private VisualElement toolbar;
    private VisualElement closeTab;

    private bool isToolbarInitializedEventInvoked;
    private bool isToolbarOpenedEventInvoked;
    private bool isToolbarHiddenEventInvoked;
    private bool isProjectSpecsBtnPressedEventInvoked;
    private bool isTaskListBtnPressedEventInvoked;
    private bool isInspectionResultsBtnPressedEventInvoked;
    private bool isHelpBtnPressedEventInvoked;
    private bool isSettingsBtnPressedEventInvoked;

    [UnitySetUp]
    public IEnumerator BeforeTest()
    {
        PanelSettings pannelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        VisualTreeAsset uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/Toolbar/Toolbar.uxml");
        
        uiGameObj = new GameObject("Main Toolbar");
        UIDocument uiDoc = uiGameObj.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = pannelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();
        rootElement = uiDoc.rootVisualElement;
        closeTab = rootElement.Q<TemplateContainer>("ToolbarClosed");
        toolbar = rootElement.Q<VisualElement>("Toolbar");

        uiController = uiGameObj.AddComponent<ToolbarUI>();
        uiController.gameObject.SetActive(true);
        yield return null;

        uiController.ToolbarInitialized.AddListener((root) => isToolbarInitializedEventInvoked = true);
        uiController.ToolbarOpened.AddListener(() => isToolbarOpenedEventInvoked = true);
        uiController.ToolbarHidden.AddListener(() => isToolbarHiddenEventInvoked = true);
        uiController.ProjectSpecsBtnPressed.AddListener(() => isProjectSpecsBtnPressedEventInvoked = true);
        uiController.TaskListBtnPressed.AddListener(() => isTaskListBtnPressedEventInvoked = true);
        uiController.InspectionResultsBtnPressed.AddListener(() => isInspectionResultsBtnPressedEventInvoked = true);
        uiController.HelpBtnPressed.AddListener(() => isHelpBtnPressedEventInvoked = true);
        uiController.SettingsBtnPressed.AddListener(() => isSettingsBtnPressedEventInvoked = true);
    }

    [TearDown]
    public void AfterTest()
    {
        isToolbarInitializedEventInvoked = false;
        isToolbarOpenedEventInvoked = false;
        isToolbarHiddenEventInvoked = false;
        isProjectSpecsBtnPressedEventInvoked = false;
        isTaskListBtnPressedEventInvoked = false;
        isInspectionResultsBtnPressedEventInvoked = false;
        isHelpBtnPressedEventInvoked = false;
        isSettingsBtnPressedEventInvoked = false;
        
        Object.Destroy(uiGameObj);
        uiController = null;
        rootElement = null;
    }

    [UnityTest]
    public IEnumerator ShowAndHideToolbarTest()
    {
        Button btnHide = toolbar.Q<Button>("BtnHideToolbar");
        Button btnOpen = closeTab.Q<Button>("BtnOpenToolbar");
        var btnHideClick = new NavigationSubmitEvent() { target = btnHide };
        var btnOpenClick = new NavigationSubmitEvent() { target = btnOpen };

        Assert.IsFalse(isToolbarInitializedEventInvoked);
        Assert.IsFalse(isToolbarOpenedEventInvoked);
        Assert.IsFalse(isToolbarHiddenEventInvoked);

        btnHide.SendEvent(btnHideClick);
        yield return null;
        Assert.IsTrue(isToolbarHiddenEventInvoked);
        Assert.IsFalse(isToolbarOpenedEventInvoked);
        Assert.AreEqual(DisplayStyle.None, toolbar.style.display.value);
        Assert.AreEqual(DisplayStyle.Flex, closeTab.style.display.value);

        btnOpen.SendEvent(btnOpenClick);
        yield return null;
        Assert.IsTrue(isToolbarOpenedEventInvoked);
        Assert.AreEqual(DisplayStyle.Flex, toolbar.style.display.value);
        Assert.AreEqual(DisplayStyle.None, closeTab.style.display.value);

        yield return null;
    }

    [UnityTest]
    public IEnumerator ToolbarButtonClickTest()
    {
        Button btnProjectSpecs = toolbar.Q<VisualElement>("ProjectSpecsBtnContainer").Q<Button>();
        var btnProjectSpecsClick = new NavigationSubmitEvent() { target = btnProjectSpecs };

        Button btnTaskList = toolbar.Q<VisualElement>("TaskListBtnContainer").Q<Button>();
        var btnTaskListClick = new NavigationSubmitEvent() { target = btnTaskList };

        Button btnInspectionResults = toolbar.Q<VisualElement>("InspectionResultsBtnContainer").Q<Button>();
        var btnInspectionResultsClick = new NavigationSubmitEvent() { target = btnInspectionResults };

        Button btnHelp = toolbar.Q<Button>("BtnHelp");
        var btnHelpClick = new NavigationSubmitEvent() { target = btnHelp };

        Button btnSettings = toolbar.Q<Button>("BtnSettings");
        var btnSettingsClick = new NavigationSubmitEvent() { target = btnSettings };

        Assert.IsFalse(isProjectSpecsBtnPressedEventInvoked);
        Assert.IsFalse(isTaskListBtnPressedEventInvoked);
        Assert.IsFalse(isInspectionResultsBtnPressedEventInvoked);
        Assert.IsFalse(isHelpBtnPressedEventInvoked);
        Assert.IsFalse(isSettingsBtnPressedEventInvoked);

        btnProjectSpecs.SendEvent(btnProjectSpecsClick);
        yield return null;
        Assert.IsTrue(isProjectSpecsBtnPressedEventInvoked);

        btnTaskList.SendEvent(btnTaskListClick);
        yield return null;
        Assert.IsTrue(isTaskListBtnPressedEventInvoked);

        btnInspectionResults.SendEvent(btnInspectionResultsClick);
        yield return null;
        Assert.IsTrue(isInspectionResultsBtnPressedEventInvoked);

        btnHelp.SendEvent(btnHelpClick);
        yield return null;
        Assert.IsTrue(isHelpBtnPressedEventInvoked);

        btnSettings.SendEvent(btnSettingsClick);
        yield return null;
        Assert.IsTrue(isSettingsBtnPressedEventInvoked);
    }
}
