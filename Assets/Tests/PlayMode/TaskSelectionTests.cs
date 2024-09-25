using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

public class TaskSelectionTests 
{
    // Init UI
    private GameObject uiGameObj;
    private TaskSelectionMenuController uiController;
    private VisualElement rootElement;
   
    private bool isCloseButtonPressedInvoked = false;
    private bool isSelectAndMountBoxesButtonInvoked = false;
    private bool isRunSupplyCableButtonInvoked = false;
    private bool isInstallDevicesButtonPressedInvoked = false;
    private bool isMenuOpenedEventInvoked = false;
    private bool isMenuClosedInvoked = false;
    
    private const string SelectAndMountBoxesButtonName = "BtnSelectAndMountBoxes";
    private const string RunSupplyCableButtonName = "BtnRunSupplyCable";
    private const string InstallDevicesButtonName = "BtnInstallDevices";
    private const string statusLabel = "StatusLabel";
    private const string CloseButtonName = "BtnClose";

    [Category("BuildServer")] 
    [UnitySetUp]
    public IEnumerator BeforeTest()
    {
        PanelSettings panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/UI Toolkit/Panel Settings.asset");
        VisualTreeAsset uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/Tasks/TaskSelectionMenu.uxml");

        if (panelSettings == null) { throw new System.ArgumentNullException(nameof(panelSettings)); }

        if (uxmlTemplate == null) { throw new System.ArgumentNullException(nameof(uxmlTemplate)); }

        uiGameObj = new("Task Selection Menu");
        UIDocument uiDoc = uiGameObj.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = panelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();
        rootElement = uiDoc.rootVisualElement;

        uiController = uiGameObj.AddComponent<TaskSelectionMenuController>();
        uiController.gameObject.SetActive(true);
        yield return null;
        
        isCloseButtonPressedInvoked = false;
        uiController.CloseButtonPressed.AddListener(() => isCloseButtonPressedInvoked = true);
        
        isSelectAndMountBoxesButtonInvoked = false;
        uiController.SelectAndMountBoxesButtonPressed.AddListener(() => isSelectAndMountBoxesButtonInvoked = true);
        
        isRunSupplyCableButtonInvoked = false;
        uiController.RunSupplyCableButtonPressed.AddListener(() => isRunSupplyCableButtonInvoked = true);
        
        isInstallDevicesButtonPressedInvoked = false;
        uiController.InstallDevicesButtonPressed.AddListener(() => isInstallDevicesButtonPressedInvoked = true);
        
        isMenuOpenedEventInvoked = false;
        uiController.MenuOpened.AddListener(() => isMenuOpenedEventInvoked = true);
        
        isMenuClosedInvoked = false;
        uiController.MenuClosed.AddListener(() => isMenuClosedInvoked = true);
    }
    
    [TearDown]
    public void AfterTest()
    {
        isCloseButtonPressedInvoked = false;
        isSelectAndMountBoxesButtonInvoked = false;
        isRunSupplyCableButtonInvoked = false; 
        isInstallDevicesButtonPressedInvoked = false;
        isMenuOpenedEventInvoked = false;
        isMenuClosedInvoked = false;
        
        Object.Destroy(uiGameObj);
        uiController = null;
        rootElement = null;
    }
    
    [Category("BuildServer")] 
    [UnityTest]
    public IEnumerator OpenAndCloseMenuTest()
    {
        Assert.IsFalse(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedInvoked);
        
        // Show
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootElement.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        Assert.IsTrue(isMenuOpenedEventInvoked);
        Assert.IsFalse(isMenuClosedInvoked);
        
        // Hide
        uiController.DisplayMenu(false);
        yield return null;
        Assert.AreEqual(rootElement.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        Assert.IsTrue(isMenuClosedInvoked);
    }
    
    [Category("BuildServer")] 
    [UnityTest]
    public IEnumerator TasksButtonClickTest()
    {
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootElement.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        
        Button mountButton = rootElement.Q<Button>(SelectAndMountBoxesButtonName);
        mountButton.SetEnabled(true);
        var mountButtonClick = new NavigationSubmitEvent() { target = mountButton };
        mountButton.SendEvent(mountButtonClick);
        yield return null;
        Assert.IsTrue(isSelectAndMountBoxesButtonInvoked);
        
        Button runSupplyBtn = rootElement.Q<Button>(RunSupplyCableButtonName);
        runSupplyBtn.SetEnabled(true);
        var runSupplyClick = new NavigationSubmitEvent() { target = runSupplyBtn };
        runSupplyBtn.SendEvent(runSupplyClick);
        yield return null;
        Assert.IsTrue(isRunSupplyCableButtonInvoked);
        
        Button installDevicesBtn = rootElement.Q<Button>(InstallDevicesButtonName);
        installDevicesBtn.SetEnabled(true);
        var installDevicesClick = new NavigationSubmitEvent() { target = installDevicesBtn };
        installDevicesBtn.SendEvent(installDevicesClick);
        yield return null;
        Assert.IsTrue(isInstallDevicesButtonPressedInvoked);
        
    }
    
    [Category("BuildServer")] 
    [UnityTest]
    public IEnumerator UpdateStatus()
    {
        uiController.DisplayMenu(true);
        Assert.AreEqual(rootElement.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);

        yield return null;
        Button selectAndMountBoxesBtn = rootElement.Q<Button>(SelectAndMountBoxesButtonName);
        Button runSupplyCableBtn = rootElement.Q<Button>(RunSupplyCableButtonName);
        Button installDevicesBtn = rootElement.Q<Button>(InstallDevicesButtonName);

        string oldMountLabelText = selectAndMountBoxesBtn.Q<Label>(statusLabel).text;
        string oldSupplyLabelText =  runSupplyCableBtn.Q<Label>(statusLabel).text;
        string oldDevicesLabelText = installDevicesBtn.Q<Label>(statusLabel).text;
        
        StyleColor oldMountLabelColour = selectAndMountBoxesBtn.Q<Label>(statusLabel).style.backgroundColor;
        StyleColor oldSupplyLabelColour =  runSupplyCableBtn.Q<Label>(statusLabel).style.backgroundColor;
        StyleColor oldDevicesLabelColour = installDevicesBtn.Q<Label>(statusLabel).style.backgroundColor;
        
        yield return null;
        uiController.UpdateDeviceInstallBtnStatus(TaskListStatus.Complete);
        uiController.UpdateSupplyTaskBtnStatus(TaskListStatus.InProgress);
        uiController.UpdateMountingTaskBtnStatus(TaskListStatus.Unavailable);
        yield return null;
        
        Label newMountLabel = selectAndMountBoxesBtn.Q<Label>(statusLabel);
        Label newSupplyLabel =  runSupplyCableBtn.Q<Label>(statusLabel);
        Label newDevicesLabel = installDevicesBtn.Q<Label>(statusLabel);
        
        Assert.AreNotEqual(oldMountLabelText, newMountLabel.text);
        Assert.AreNotEqual(oldMountLabelColour, newMountLabel.style.backgroundColor);
        
        Assert.AreNotEqual(oldSupplyLabelText, newSupplyLabel.text);
        Assert.AreNotEqual(oldSupplyLabelColour, newSupplyLabel.style.backgroundColor);
        
        Assert.AreNotEqual(oldDevicesLabelText, newDevicesLabel.text);
        Assert.AreNotEqual(oldDevicesLabelColour, newDevicesLabel.style.backgroundColor);

    }
    
    [Category("BuildServer")] 
    [UnityTest]
    public IEnumerator UpdateTasksCompletionNumber()
    {  
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootElement.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);

        Button selectAndMountBoxesBtn = rootElement.Q<Button>(SelectAndMountBoxesButtonName);
        Button runSupplyCableBtn = rootElement.Q<Button>(RunSupplyCableButtonName);
        Button installDevicesBtn = rootElement.Q<Button>(InstallDevicesButtonName);
                
        string oldMountLabelText = selectAndMountBoxesBtn.Q<Label>("LabelTaskCount").text;
        string oldSupplyLabelText =  runSupplyCableBtn.Q<Label>("LabelTaskCount").text;
        string oldDevicesLabelText = installDevicesBtn.Q<Label>("LabelTaskCount").text;
       
        uiController.UpdateMountingCompleteTasksNum(2);
        uiController.UpdateSupplyCableCompletedTasksNum(4);
        uiController.UpdateDevicesCompletedTasksNum(3);
        
        string newMountLabelText = selectAndMountBoxesBtn.Q<Label>("LabelTaskCount").text;
        string newSupplyLabelText =  runSupplyCableBtn.Q<Label>("LabelTaskCount").text;
        string newDevicesLabelText = installDevicesBtn.Q<Label>("LabelTaskCount").text;
        
        Assert.AreNotEqual(oldMountLabelText, newMountLabelText);
        Assert.AreNotEqual(oldSupplyLabelText, newSupplyLabelText);
        Assert.AreNotEqual(oldDevicesLabelText, newDevicesLabelText);

    }
    
    [Category("BuildServer")] 
    [UnityTest]
    public IEnumerator CloseMenuWithButtonTest()
    {
        uiController.DisplayMenu(true);
        yield return null;
        Assert.AreEqual(rootElement.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.Flex);
        Assert.IsFalse(isCloseButtonPressedInvoked);
        
        Button btnClose = rootElement.Q<Button>(CloseButtonName);
        var btnCloseClick = new NavigationSubmitEvent() { target = btnClose };
        // Click on close button
        btnClose.SendEvent(btnCloseClick);
        yield return null;
        Assert.AreEqual(rootElement.style.display, (StyleEnum<DisplayStyle>)DisplayStyle.None);
        Assert.IsTrue(isCloseButtonPressedInvoked);
    }
    
}
