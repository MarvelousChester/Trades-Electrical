using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityEditor;
using VARLab.TradesElectrical;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class ItemSelectionMenuUITests
{
    private GameObject objMenu;
    private ItemSelectionMenuController uiController;
    private VisualElement rootContainer;
    private readonly List<TemplateContainer> subMenus = new();

    private bool isMenuOpenedEventInvoked = false;
    private bool isMenuClosedEventInvoked = false;
    private bool isMenuDiscardedEventInvoked = false;
    private bool isCloseButtonPressedEventInvoked = false;
    private bool isBackButtonPressedEventInvoked = false;
    private Task selectedTask = Task.None;
    private Task defaultTabOpenedOn;
    private MountableName selectedItem = MountableName.None;
    private Task disabledtask = Task.MountFanBox;

    private const string BackButtonName = "BtnBack";
    private const string CloseButtonName = "BtnClose";
    private const string MainBodyName = "BodyMain";
    private const string GangBoxesSubBodyName = "BodySubBoxesMountGangBox";
    private const string FanBoxesSubBodyName = "BodySubBoxesMountFanBox";
    private const string GangBoxesTabButtonName = "BtnGangBox";
    private const string TwoGangBoxButtonName = "BtnTwoGangBox";

    [UnitySetUp]
    [Category("BuildServer")]
    public IEnumerator Setup()
    {
        PanelSettings pannelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        VisualTreeAsset uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/Item Selection/Item Selection Menu.uxml");

        objMenu = new("Item Selection Menu Test");
        UIDocument uiDoc = objMenu.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = pannelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();

        uiController = objMenu.AddComponent<ItemSelectionMenuController>();
        rootContainer = uiDoc.rootVisualElement;
        uiController.gameObject.SetActive(true);
        yield return null;
        defaultTabOpenedOn = uiController.MountableUITabOrderLeftToRightList.First();
        rootContainer.Query<TemplateContainer>(className: "sub").ForEach(subMenu =>
        {
            subMenus.Add(subMenu);
        });

        isMenuOpenedEventInvoked = false;
        uiController.MenuOpened.AddListener(() => isMenuOpenedEventInvoked = true);
        
        isMenuClosedEventInvoked = false;
        uiController.MenuClosed.AddListener(() => isMenuClosedEventInvoked = true);
        
        isCloseButtonPressedEventInvoked = false;
        uiController.CloseButtonPressed.AddListener(() => isCloseButtonPressedEventInvoked = true);

        isBackButtonPressedEventInvoked = false;
        uiController.BackButtonPressed.AddListener(() => isBackButtonPressedEventInvoked = true);

        isMenuDiscardedEventInvoked = false;
        uiController.MenuDiscarded.AddListener(() => isMenuDiscardedEventInvoked = true);

        selectedTask = Task.None;
        uiController.TaskSelected.AddListener((newTask) => selectedTask = newTask);

        selectedItem = MountableName.None;
        uiController.ItemSelected.AddListener((item) => { selectedItem = item; });
    }

    [TearDown]
    public void TearDown()
    {
        isMenuOpenedEventInvoked = false;
        isMenuClosedEventInvoked = false;
        isMenuDiscardedEventInvoked = false;
        isCloseButtonPressedEventInvoked = false;
        isBackButtonPressedEventInvoked = false;
        selectedItem = MountableName.None;
        selectedTask = Task.None;

        Object.Destroy(objMenu);
        objMenu = null;
        uiController = null;
        rootContainer = null;
        subMenus.Clear();
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ShowAndHideMenuTest()
    {
        Assert.IsFalse(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);

        // Show
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);
        Assert.AreEqual(defaultTabOpenedOn, selectedTask);

        Assert.IsTrue(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);

        // Hide
        uiController.DisplayMenu(false);
        yield return null;
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
        Assert.IsTrue(isMenuClosedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator OpenPreviousTabTest()
    {
        var bodyMain = rootContainer.Q<VisualElement>(MainBodyName);
        var bodySubMenu = rootContainer.Q<TemplateContainer>(GangBoxesSubBodyName);

        // Pre-check
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, bodyMain.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, bodySubMenu.style.display);
        Assert.AreEqual(Task.None, selectedTask);

        // Simulate GangBox as previous tab
        uiController.DisplayMenu(Task.MountGangBox);
        yield return null;
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, bodyMain.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, bodySubMenu.style.display);
        Assert.AreEqual(Task.MountGangBox, selectedTask);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator OpenSubMenuTest()
    {
        var bodyMain = rootContainer.Q<VisualElement>(MainBodyName);
        var defaultBodySubMenu = rootContainer.Q<TemplateContainer>(FanBoxesSubBodyName);
        var selectedBodySubMenu = rootContainer.Q<TemplateContainer>(GangBoxesSubBodyName);
        
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, bodyMain.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, defaultBodySubMenu.style.display);
        Assert.AreEqual(uiController.MountableUITabOrderLeftToRightList.First(), selectedTask);

        Button btnBoxes = rootContainer.Q<Button>(GangBoxesTabButtonName);
        var btnBoxesClick = new NavigationSubmitEvent() { target = btnBoxes };
        // Click on Select Gang Box on main menu
        btnBoxes.SendEvent(btnBoxesClick);
        yield return null;

        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, bodyMain.style.display );
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, selectedBodySubMenu.style.display);
        Assert.AreEqual(Task.MountGangBox, selectedTask);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator GoBackFromSubMenuTest()
    {
        var bodyMain = rootContainer.Q<VisualElement>(MainBodyName);
        var bodySubMenu = rootContainer.Q<TemplateContainer>(GangBoxesSubBodyName);

        yield return OpenSubMenu();

        var backBtnContainer = rootContainer.Q<VisualElement>("BackBtnContainer");
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, backBtnContainer.style.display);
        Assert.IsFalse(isMenuDiscardedEventInvoked);
        Assert.IsFalse(isBackButtonPressedEventInvoked);

        Button backBtn = rootContainer.Q<Button>(BackButtonName);
        var backBtnClick = new NavigationSubmitEvent() { target = backBtn };
        // Click on back button
        backBtn.SendEvent(backBtnClick);
        yield return null;

        Assert.IsTrue(isMenuDiscardedEventInvoked);
        Assert.IsTrue(isBackButtonPressedEventInvoked);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, bodyMain.style.display);
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, backBtnContainer.style.display);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator CloseMenuUsingCloseButtonTest()
    {
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, rootContainer.style.display);
        Assert.IsFalse(isCloseButtonPressedEventInvoked);
        Assert.IsFalse(isMenuDiscardedEventInvoked);
        
        Button btnClose = rootContainer.Q<Button>(CloseButtonName);
        var btnCloseClick = new NavigationSubmitEvent() { target = btnClose };
        // Click on close button
        btnClose.SendEvent(btnCloseClick);
        yield return null;
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
        Assert.IsTrue(isCloseButtonPressedEventInvoked);
        Assert.IsTrue(isMenuDiscardedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator SelectItemFromOptionsTest()
    {
        yield return OpenSubMenu();
        Assert.AreEqual(selectedItem, MountableName.None);

        Button btn2GangBox = rootContainer.Q<Button>(TwoGangBoxButtonName);
        var btn2GangBoxClick = new NavigationSubmitEvent() { target = btn2GangBox };
        // Click on "2-1/2" 2-Gang Box" button on "Select a Box" sub menu
        btn2GangBox.SendEvent(btn2GangBoxClick);
        yield return null;

        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, rootContainer.style.display);
        Assert.AreEqual(selectedItem, MountableName.TwoGangBox);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator DisableAllTaskOptions()
    {
        var bodySubMenu = rootContainer.Q<TemplateContainer>(FanBoxesSubBodyName);
        
        uiController.DisplayMenu(true);
        uiController.DisableAllTaskOptions(disabledtask);
        yield return null;
        Button btn1 = bodySubMenu.Q<Button>("BtnOctagonalBox");
        Button btn2 = bodySubMenu.Q<Button>("BtnSquareBox");
        Button btn3 = bodySubMenu.Q<Button>("BtnFanBox");
        Button btn4 = bodySubMenu.Q<Button>("BtnOctagonalBracketBox");

        Assert.IsTrue(btn1.enabledSelf == false);
        Assert.IsTrue(btn2.enabledSelf == false);
        Assert.IsTrue(btn3.enabledSelf == false);
        Assert.IsTrue(btn4.enabledSelf == false);

    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator DisableSelectedOption()
    {
        var bodySubMenu = rootContainer.Q<TemplateContainer>(FanBoxesSubBodyName);
        uiController.DisplayMenu(true);
        Button btn1 = bodySubMenu.Q<Button>("BtnOctagonalBox");
        var optionBtnClick = new NavigationSubmitEvent() { target = btn1 };
        btn1.SendEvent(optionBtnClick);
        uiController.DisableSelectedOption(disabledtask);
        yield return null;
        Assert.IsTrue(btn1.enabledSelf == false);
    }


    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator DisableTaskOption()
    {
        var bodySubMenu = rootContainer.Q<TemplateContainer>(FanBoxesSubBodyName);
        uiController.DisplayMenu(true);
        Button btn1 = bodySubMenu.Q<Button>("BtnOctagonalBox");
        uiController.DisableTaskOption(disabledtask,MountableName.OctagonalBox);
        yield return null;

        Assert.IsTrue(btn1.enabledSelf == false);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator EnableOnlySelectedOption()
    {
        var bodySubMenu = rootContainer.Q<TemplateContainer>(FanBoxesSubBodyName);
        uiController.DisplayMenu(true);
        Button btn1 = bodySubMenu.Q<Button>("BtnOctagonalBox");
        var optionBtnClick = new NavigationSubmitEvent() { target = btn1 };
        btn1.SendEvent(optionBtnClick);
        uiController.EnableOnlySelectedOption(disabledtask);
        yield return null;
        Button btn2 = bodySubMenu.Q<Button>("BtnSquareBox");
        Button btn3 = bodySubMenu.Q<Button>("BtnFanBox");
        Button btn4 = bodySubMenu.Q<Button>("BtnOctagonalBracketBox");

        Assert.IsTrue(btn2.enabledSelf == false);
        Assert.IsTrue(btn3.enabledSelf == false);
        Assert.IsTrue(btn4.enabledSelf == false);
        Assert.IsTrue(btn1.enabledSelf);
    }


    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator EnableSelectedOption()
    {
        var bodySubMenu = rootContainer.Q<TemplateContainer>(FanBoxesSubBodyName);
        uiController.DisplayMenu(true);
        Button btn1 = bodySubMenu.Q<Button>("BtnOctagonalBox");
        var optionBtnClick = new NavigationSubmitEvent() { target = btn1 };
        btn1.SendEvent(optionBtnClick);
        uiController.DisableSelectedOption(disabledtask);
        yield return null;
        Assert.IsTrue(btn1.enabledSelf == false);

        optionBtnClick = new NavigationSubmitEvent() { target = btn1 };
        btn1.SendEvent(optionBtnClick);
        uiController.EnableSelectedOption(disabledtask);
        yield return null;
        Assert.IsTrue(btn1.enabledSelf);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator EnableMenuWithEmptyTask()
    {
        Task emptyTask = Task.None;
        uiController.DisplayMenu(emptyTask);
        yield return null;

        var bodySubMenu = rootContainer.Q<TemplateContainer>(FanBoxesSubBodyName);
        Assert.IsTrue(bodySubMenu.style.display == DisplayStyle.None);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator SetNewDefaultTab()
    {
        var bodySubMenu = rootContainer.Q<TemplateContainer>(GangBoxesSubBodyName);
        Task newTask = Task.MountGangBox;
        uiController.SetNewDefaultTaskTab(newTask);
        uiController.DisplayMenu(true);
        yield return null;

        Assert.IsTrue(bodySubMenu.style.display == DisplayStyle.Flex);
    }
    private IEnumerator OpenSubMenu()
    {
        uiController.DisplayMenu(true);

        Button btnBoxes = rootContainer.Q<Button>(GangBoxesTabButtonName);
        var btnBoxesClick = new NavigationSubmitEvent() { target = btnBoxes };
        // Click on Select Gang Box button on main menu
        btnBoxes.SendEvent(btnBoxesClick);
        yield return null;
    }
}
