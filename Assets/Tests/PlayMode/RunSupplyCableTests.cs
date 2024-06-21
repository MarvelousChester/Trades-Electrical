using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;
public class RunSupplyCableTests
{
    private GameObject objMenu;
    private RunSupplyCableController uiController;
    private VisualElement rootContainer;

    private bool isMenuOpenedEventInvoked = false;
    private bool isMenuClosedEventInvoked = false;
    private bool isCloseButtonPressedEventInvoked = false;
    private bool isBackButtonPressedEventInvoked = false;
    private bool isConnectCablesButtonPressedEventInvoked = false;
    private bool isTermiknateCablesButtonPressedEventInvoked = false;

    private const string CloseButtonName = "BtnClose";
    private const string BackButtonName = "BtnBack";
    private const string ConnectCablesToBoxName = "BtnConnectCablesToBoxes";
    private const string TerminateCablesInBoxName = "BtnTerminateCables";
    [UnitySetUp]
    public IEnumerator Setup()
    {
        PanelSettings pannelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        VisualTreeAsset uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/RunSupplyCableMenu.uxml");

        objMenu = new("Run Supply Cables Menu Test");
        UIDocument uiDoc = objMenu.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = pannelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();

        uiController = objMenu.AddComponent<RunSupplyCableController>();
        rootContainer = uiDoc.rootVisualElement;
        uiController.gameObject.SetActive(true);
        yield return null;

        isMenuOpenedEventInvoked = false;
        uiController.MenuOpened.AddListener(() => isMenuOpenedEventInvoked = true);

        isMenuClosedEventInvoked = false;
        uiController.MenuClosed.AddListener(() => isMenuClosedEventInvoked = true);

        isCloseButtonPressedEventInvoked = false;
        uiController.CloseButtonPressed.AddListener(() => isCloseButtonPressedEventInvoked = true);

        isBackButtonPressedEventInvoked = false;
        uiController.BackButtonPressed.AddListener(() => isBackButtonPressedEventInvoked= true);

        isConnectCablesButtonPressedEventInvoked = false;
        uiController.ConnectCablesButtonPressed.AddListener(() => isConnectCablesButtonPressedEventInvoked = true);

        isTermiknateCablesButtonPressedEventInvoked = false;
        uiController.TerminateCablesButtonPressed.AddListener(() => isTermiknateCablesButtonPressedEventInvoked = true);

    }

    [TearDown]
    public void TearDown()
    {
        isMenuOpenedEventInvoked = false;
        isMenuClosedEventInvoked = false;
        isCloseButtonPressedEventInvoked = false;
        isBackButtonPressedEventInvoked = false;
        isConnectCablesButtonPressedEventInvoked = false;
        isTermiknateCablesButtonPressedEventInvoked = false;
        Object.Destroy(objMenu);
        objMenu = null;
        uiController = null;
        rootContainer = null;
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ShowMenuTest()
    {
        Assert.IsFalse(isMenuOpenedEventInvoked);
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        Assert.IsTrue(isMenuOpenedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator CloseMenuTest()
    {
        Assert.IsFalse(isMenuClosedEventInvoked);
        uiController.DisplayMenu(false);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        Assert.IsTrue(isMenuClosedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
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
    [Category("BuildServer")]
    public IEnumerator BackButtonPressedTest()
    {
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        Assert.IsFalse(isBackButtonPressedEventInvoked);

        Button btnBack = rootContainer.Q<Button>(BackButtonName);
        var btnBackClick = new NavigationSubmitEvent() { target = btnBack };
       
        btnBack.SendEvent(btnBackClick);

        Assert.IsTrue(isBackButtonPressedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ConnectCablesPressedTest()
    {
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        Assert.IsFalse(isConnectCablesButtonPressedEventInvoked);

        Button btnConnectCables = rootContainer.Q<Button>(ConnectCablesToBoxName);
        var btnConnectClick = new NavigationSubmitEvent() { target = btnConnectCables };

       btnConnectCables.SendEvent(btnConnectClick);

        Assert.IsTrue(isConnectCablesButtonPressedEventInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator TerminateCablesPressedTest()
    {
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootContainer.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        Assert.IsFalse(isTermiknateCablesButtonPressedEventInvoked);

        Button btnTermiante = rootContainer.Q<Button>(TerminateCablesInBoxName);
        var btnTerminateClick = new NavigationSubmitEvent() { target = btnTermiante };

       btnTermiante.SendEvent(btnTerminateClick);

        Assert.IsTrue(isTermiknateCablesButtonPressedEventInvoked);
    }
}
