using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

public class ToolbarControllerTests
{
    private GameObject uiGameObj;
    private ToolbarController uiController;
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

        uiController = uiGameObj.AddComponent<ToolbarController>();
        uiController.gameObject.SetActive(true);
        yield return null;

        uiController.Initialized.AddListener((root) => isToolbarInitializedEventInvoked = true);
        uiController.Shown.AddListener(() => isToolbarOpenedEventInvoked = true);
        uiController.Hidden.AddListener(() => isToolbarHiddenEventInvoked = true);
        uiController.ProjectSpecsButtonPressed.AddListener(() => isProjectSpecsBtnPressedEventInvoked = true);
        uiController.TaskListButtonPressed.AddListener(() => isTaskListBtnPressedEventInvoked = true);
        uiController.InspectionResultsButtonPressed.AddListener(() => isInspectionResultsBtnPressedEventInvoked = true);
        uiController.HelpButtonPressed.AddListener(() => isHelpBtnPressedEventInvoked = true);
        uiController.SettingsButtonPressed.AddListener(() => isSettingsBtnPressedEventInvoked = true);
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
        Button btnProjectSpecs = toolbar.Q<VisualElement>(ToolbarController.ProjectsSpecsButtonId).Q<Button>();
        var btnProjectSpecsClick = new NavigationSubmitEvent() { target = btnProjectSpecs };

        Button btnTaskList = toolbar.Q<VisualElement>(ToolbarController.TaskListButtonId).Q<Button>();
        var btnTaskListClick = new NavigationSubmitEvent() { target = btnTaskList };

        Button btnInspectionResults = toolbar.Q<VisualElement>(ToolbarController.InspectionResultsButtonId).Q<Button>();
        btnInspectionResults.SetEnabled(true);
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
        Assert.IsFalse(isHelpBtnPressedEventInvoked); // Help button is disabled until it is needed

        btnSettings.SendEvent(btnSettingsClick);
        yield return null;
        Assert.IsTrue(isSettingsBtnPressedEventInvoked);
    }

    [UnityTest]
    public IEnumerator FocusOnTaskListBtnTest()
    {
        Button btnTaskList = toolbar.Q<VisualElement>(ToolbarController.TaskListButtonId).Q<Button>();
        Button btnInspectionResults = toolbar.Q<VisualElement>(ToolbarController.InspectionResultsButtonId).Q<Button>();
        Button btnProjectSpecs = toolbar.Q<VisualElement>(ToolbarController.ProjectsSpecsButtonId).Q<Button>();
        uiController.FocusOnTaskListBtn();

        yield return null;
        Assert.IsTrue(btnTaskList.enabledSelf);
        Assert.IsFalse(btnInspectionResults.enabledSelf);
        Assert.IsTrue(btnProjectSpecs.enabledSelf);
    }

    [UnityTest]
    public IEnumerator FocusOnProjectSpecsTest()
    {
        Button btnTaskList = toolbar.Q<VisualElement>(ToolbarController.TaskListButtonId).Q<Button>();
        Button btnInspectionResults = toolbar.Q<VisualElement>(ToolbarController.InspectionResultsButtonId).Q<Button>();
        Button btnProjectSpecs = toolbar.Q<VisualElement>(ToolbarController.ProjectsSpecsButtonId).Q<Button>();
        uiController.FocusOnProjectSpecs();

        yield return null;
        Assert.IsFalse(btnTaskList.enabledSelf);
        Assert.IsTrue(btnProjectSpecs.enabledSelf);
        Assert.IsFalse(btnInspectionResults.enabledSelf);
    }

    [UnityTest]
    public IEnumerator FocusOnInspectionResultsTest()
    {
        Button btnTaskList = toolbar.Q<VisualElement>(ToolbarController.TaskListButtonId).Q<Button>();
        Button btnInspectionResults = toolbar.Q<VisualElement>(ToolbarController.InspectionResultsButtonId).Q<Button>();
        Button btnProjectSpecs = toolbar.Q<VisualElement>(ToolbarController.ProjectsSpecsButtonId).Q<Button>();
        uiController.FocusInspectionResults();

        yield return null;
        Assert.IsFalse(btnTaskList.enabledSelf);
        Assert.IsFalse(btnProjectSpecs.enabledSelf);
        Assert.IsTrue(btnInspectionResults.enabledSelf);
    }

    [UnityTest]
    public IEnumerator ResetFocusTest()
    {
        Button btnTaskList = toolbar.Q<VisualElement>(ToolbarController.TaskListButtonId).Q<Button>();
        Button btnInspectionResults = toolbar.Q<VisualElement>(ToolbarController.InspectionResultsButtonId).Q<Button>();
        Button btnProjectSpecs = toolbar.Q<VisualElement>(ToolbarController.ProjectsSpecsButtonId).Q<Button>();
        uiController.ResetFocus();

        yield return null;
        Assert.IsTrue(btnTaskList.enabledSelf);
        Assert.IsTrue(btnProjectSpecs.enabledSelf);
        Assert.IsFalse(btnInspectionResults.enabledSelf);
    }

    [UnityTest]
    public IEnumerator SetTaskListBtnOnTest()
    {
        Button btnTaskList = toolbar.Q<VisualElement>(ToolbarController.TaskListButtonId).Q<Button>();

        yield return null;
        uiController.SetTaskListBtnOn(true);
        Assert.IsTrue(btnTaskList.enabledSelf);

        yield return null;
        uiController.SetTaskListBtnOn(false);
        Assert.IsFalse(btnTaskList.enabledSelf);
    }

    [UnityTest]
    public IEnumerator SetProjectSpecsBtnOnTest()
    {
        Button btnProjectSpecs = toolbar.Q<VisualElement>(ToolbarController.ProjectsSpecsButtonId).Q<Button>();

        yield return null;
        uiController.SetProjectSpecsBtnOn(true);
        Assert.IsTrue(btnProjectSpecs.enabledSelf);

        yield return null;
        uiController.SetProjectSpecsBtnOn(false);
        Assert.IsFalse(btnProjectSpecs.enabledSelf);
    }

    [UnityTest]
    public IEnumerator SetInspectionResultsBtnOnTest()
    {
        Button btnInspectionResults = toolbar.Q<VisualElement>(ToolbarController.InspectionResultsButtonId).Q<Button>();

        yield return null;
        uiController.SetInspectionResultsBtnOn(true);
        Assert.IsTrue(btnInspectionResults.enabledSelf);

        yield return null;
        uiController.SetInspectionResultsBtnOn(false);
        Assert.IsFalse(btnInspectionResults.enabledSelf);
    }

    [UnityTest]
    public IEnumerator ResetSelectedbuttonTest()
    {
        List<VisualElement> optionButtonArray = toolbar.Query<VisualElement>(className: ToolbarController.ClassTaskButton).ToList();

        uiController.ResetSelectedButton();

        yield return null;
        foreach (VisualElement btnContainer in optionButtonArray)
        {
            Assert.IsFalse(btnContainer.ClassListContains(ToolbarController.ClassTaskButtonSelected));
        }
    }


}
