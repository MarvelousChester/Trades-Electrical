using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityEditor;
using VARLab.TradesElectrical;
using System.Collections.Generic;

public class ItemSelectionMenuUITests
{
    private GameObject objMenu;
    private ItemSelectionMenuController uiController;
    private VisualElement rootContainer;
    private readonly List<TemplateContainer> subMenus = new();

    private bool isMenuOpenedEventInvoked = false;
    private bool isMenuClosedEventInvoked = false;
    private bool isCloseButtonPressedEventInvoked = false;
    private MountableType selectedItem = MountableType.None;

    private const string BackButtonName = "BtnBack";
    private const string CloseButtonName = "BtnClose";
    private const string MainBodyName = "BodyMain";
    private const string BoxesBodyName = "BodyTypeBoxes";
    private const string BoxesButtonName = "BtnTypeBoxes";
    private const string TwoGangBoxButtonName = "BtnTwoGangBox";

    [UnitySetUp]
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

        selectedItem = MountableType.None;
        uiController.ItemSelected.AddListener((item) => { selectedItem = item; });
    }

    [TearDown]
    public void TearDown()
    {
        isMenuOpenedEventInvoked = false;
        isMenuClosedEventInvoked = false;
        isCloseButtonPressedEventInvoked = false;
        selectedItem = MountableType.None;

        Object.Destroy(objMenu);
        objMenu = null;
        uiController = null;
        rootContainer = null;
        subMenus.Clear();
    }

    [UnityTest]
    public IEnumerator ShowAndHideMenuTest()
    {
        Assert.IsFalse(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);

        // Show
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        foreach (var subMenu in subMenus)
        {
            Assert.AreEqual(subMenu.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        }
        Assert.IsTrue(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedEventInvoked);

        // Hide
        uiController.DisplayMenu(false);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        foreach (var subMenu in subMenus)
        {
            Assert.AreEqual(subMenu.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        }
        Assert.IsTrue(isMenuClosedEventInvoked);
    }

    [UnityTest]
    public IEnumerator OpenSubMenuTest()
    {
        var bodyMain = rootContainer.Q<TemplateContainer>(MainBodyName);
        var bodySubMenu = rootContainer.Q<TemplateContainer>(BoxesBodyName);

        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(bodyMain.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        Assert.AreEqual(bodySubMenu.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);

        Button btnBoxes = rootContainer.Q<Button>(BoxesButtonName);
        var btnBoxesClick = new NavigationSubmitEvent() { target = btnBoxes };
        // Click on Select Type - Boxes button on main menu
        btnBoxes.SendEvent(btnBoxesClick);
        yield return null;

        Assert.AreEqual(bodyMain.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        Assert.AreEqual(bodySubMenu.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
    }

    [UnityTest]
    public IEnumerator GoBackFromSubMenuTest()
    {
        var bodyMain = rootContainer.Q<TemplateContainer>(MainBodyName);
        var bodySubMenu = rootContainer.Q<TemplateContainer>(BoxesBodyName);

        yield return OpenSubMenu();

        var backBtnContainer = rootContainer.Q<VisualElement>("BackBtnContainer");
        Assert.AreEqual(backBtnContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);

        Button backBtn = rootContainer.Q<Button>(BackButtonName);
        var backBtnClick = new NavigationSubmitEvent() { target = backBtn };
        // Click on back button on sub menu
        backBtn.SendEvent(backBtnClick);
        yield return null;

        Assert.AreEqual(bodyMain.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        Assert.AreEqual(backBtnContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        Assert.AreEqual(bodySubMenu.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        foreach (var subMenu in subMenus)
        {
            Assert.AreEqual(subMenu.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        }
    }

    [UnityTest]
    public IEnumerator CloseMenuUsingCloseButtonTest()
    {
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        Assert.IsFalse(isCloseButtonPressedEventInvoked);
        
        Button btnClose = rootContainer.Q<Button>(CloseButtonName);
        var btnCloseClick = new NavigationSubmitEvent() { target = btnClose };
        // Click on close button on main menu
        btnClose.SendEvent(btnCloseClick);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        Assert.IsTrue(isCloseButtonPressedEventInvoked);
    }

    [UnityTest]
    public IEnumerator SelectItemFromOptionsTest()
    {
        yield return OpenSubMenu();
        Assert.AreEqual(selectedItem, MountableType.None);

        Button btn2GangBox = rootContainer.Q<Button>(TwoGangBoxButtonName);
        var btn2GangBoxClick = new NavigationSubmitEvent() { target = btn2GangBox };
        // Click on "2-1/2" 2-Gang Box" button on "Select a Box" sub menu
        btn2GangBox.SendEvent(btn2GangBoxClick);
        yield return null;

        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        Assert.AreEqual(selectedItem, MountableType.TwoGangBox);
    }

    private IEnumerator OpenSubMenu()
    {
        uiController.DisplayMenu(true);

        Button btnBoxes = rootContainer.Q<Button>(BoxesButtonName);
        var btnBoxesClick = new NavigationSubmitEvent() { target = btnBoxes };
        // Click on Select Type - Boxes button on main menu
        btnBoxes.SendEvent(btnBoxesClick);
        yield return null;
    }
}
