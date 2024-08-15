using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VARLab.TradesElectrical;

public class TaskHandlerTests
{
    private TaskHandler taskHandler;
    private EquipmentFactory equipmentFactory;

    private bool mountableUpdatedInvoked;
    private bool swapMountableInvoked;
    private bool previewingMountLocationsInvoked;
    private bool taskCompletedInvoked;
    private bool showEquipmentSelectionMenuInvoked;
    private bool cableMountingTaskSelectedInvoked;
    private bool previewCableInvoked;
    private bool swapCableInvoked;
    private bool showSupplyCableSelectionMenuInvoked;

    // Currently testing states. These mostly set by UnityEvent callbacks. Refer to SetupEvents().
    private BoxMountingTask currentBoxMountingTask;
    private CableMountingTask currentCableMountingTask;
    private MountableName currentMountableName;
    private Task currentTask;

    [UnitySetUp]
    [Category("BuildServer")]
    public IEnumerator BeforeTest()
    {
        const string testScenePath = "Assets/Tests/PlayMode/TestScenes/TaskHandlerTest.unity";
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
            testScenePath, new LoadSceneParameters(LoadSceneMode.Single));

        GameObject[] allObjects = TestUtils.GetAllObjects();
        (_, taskHandler) = TestUtils.FindGameObject<TaskHandler>(allObjects, "Task Handler");
        (_, equipmentFactory) = TestUtils.FindGameObject<EquipmentFactory>(allObjects, "Equipment Factory");

        SetupEvents();

        yield return null;
    }

    [TearDown]
    [Category("BuildServer")]
    public void AfterTest()
    {
        SceneManager.UnloadSceneAsync("TaskHandlerTest");

        mountableUpdatedInvoked = false;
        swapMountableInvoked = false;
        previewingMountLocationsInvoked = false;
        taskCompletedInvoked = false;
        showEquipmentSelectionMenuInvoked = false;
        cableMountingTaskSelectedInvoked = false;
        previewCableInvoked = false;
        swapCableInvoked = false;
        showSupplyCableSelectionMenuInvoked = false;

        currentBoxMountingTask = null;
        currentCableMountingTask = null;
        currentMountableName = MountableName.None;
        currentTask = Task.None;
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator MountableSelectedTest()
    {
        const Task selectedTask = Task.MountLightBox;
        const MountableName selectedMountableName = MountableName.OctagonalBox;
        MountingTask expectedMountingTask = GameObject.Find("Mount Light Box Task").GetComponent<BoxMountingTask>();

        Assert.AreEqual(null, currentBoxMountingTask);

        yield return SelectBoxMountingTaskAndBoxFromMenu(selectedTask, selectedMountableName);

        Assert.AreEqual(expectedMountingTask, currentBoxMountingTask);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator MountableEditThroughTaskMenu()
    {
        const Task selectedTask = Task.MountGangBox;
        const MountableName firstMountableSelection = MountableName.DeviceBox;
        BoxMountingTask expectedMountingTask = GameObject.Find("Mount Gang Box Task").GetComponent<BoxMountingTask>();

        yield return MountBoxThroughMenuForFirstTime(selectedTask, firstMountableSelection, expectedMountingTask);

        // Fast-forward to user selecting a location and done confirming it
        previewingMountLocationsInvoked = false;

        const MountableName secondMountableSelection = MountableName.TwoGangBox;
        // Editing a mounted box through the Select & Mount Box menu
        taskHandler.OnMountingTaskClick(selectedTask);
        taskHandler.OnMountableSelected(secondMountableSelection);
        yield return null;

        Assert.AreEqual(expectedMountingTask, currentBoxMountingTask);
        // When swapping a box through the menu, SwapMountable should have MountableName = None
        Assert.AreEqual(MountableName.None, currentMountableName);
        Assert.IsTrue(swapMountableInvoked);
        Assert.IsTrue(previewingMountLocationsInvoked);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ReplaceMountableByClickingOnIt()
    {
        const Task selectedTask = Task.MountGangBox;
        const MountableName firstMountableSelection = MountableName.DeviceBox;
        BoxMountingTask expectedMountingTask = GameObject.Find("Mount Gang Box Task").GetComponent<BoxMountingTask>();

        yield return MountBoxThroughMenuForFirstTime(selectedTask, firstMountableSelection, expectedMountingTask);

        // Fast-forward to user selecting a location and done confirming it
        previewingMountLocationsInvoked = false;
        // Reset currentTask
        currentTask = Task.None;

        Assert.IsFalse(showEquipmentSelectionMenuInvoked);

        // Click on Replace option of edit mounted object dialog
        taskHandler.OnMountableReplace(expectedMountingTask);

        Assert.IsTrue(showEquipmentSelectionMenuInvoked);
        Assert.AreEqual(expectedMountingTask.TaskName, currentTask);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator MoveMountableByClickingOnIt()
    {
        const Task selectedTask = Task.MountGangBox;
        const MountableName firstMountableSelection = MountableName.DeviceBox;
        BoxMountingTask expectedMountingTask = GameObject.Find("Mount Gang Box Task").GetComponent<BoxMountingTask>();

        yield return MountBoxThroughMenuForFirstTime(selectedTask, firstMountableSelection, expectedMountingTask);

        // Fast-forward to user selecting a location and done confirming it
        previewingMountLocationsInvoked = false;
        // Reset currentTask
        currentMountableName = MountableName.None;
        mountableUpdatedInvoked = false;

        // Click on Move option of edit mounted object dialog
        taskHandler.OnMountableMove(expectedMountingTask);

        Assert.IsTrue(previewingMountLocationsInvoked);
        Assert.IsTrue(mountableUpdatedInvoked);
        Assert.AreEqual(expectedMountingTask.SelectedMountable.Name, currentMountableName);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator SelectAndMountASupplyCable()
    {
        const Task selectedTask = Task.ConnectLightBoxToGangBox;
        const MountableName selectedMountableName = MountableName.LightToGangB;
        CableMountingTask expectedMountingTask =
            GameObject.Find("Connect Light Box to Gang Task").GetComponent<CableMountingTask>();

        Assert.AreEqual(null, currentCableMountingTask);
        Assert.AreEqual(MountableName.None, currentMountableName);

        yield return SelectSupplyCableFromMenu(selectedTask, selectedMountableName);

        Assert.AreEqual(expectedMountingTask, currentCableMountingTask);
        Assert.AreEqual(selectedMountableName, currentMountableName);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator ReplaceSupplyCableThroughScene()
    {
        const Task selectedTask = Task.ConnectLightBoxToGangBox;
        const MountableName oldMountableName = MountableName.LightToGangB;
        CableMountingTask expectedMountingTask =
            GameObject.Find("Connect Light Box to Gang Task").GetComponent<CableMountingTask>();

        Assert.AreEqual(null, currentCableMountingTask);
        Assert.AreEqual(MountableName.None, currentMountableName);

        yield return SelectSupplyCableFromMenu(selectedTask, oldMountableName);

        Assert.AreEqual(expectedMountingTask, currentCableMountingTask);
        Assert.AreEqual(oldMountableName, currentMountableName);

        // Reset event states before replacing the cable
        cableMountingTaskSelectedInvoked = false;
        previewCableInvoked = false;
        
        Assert.IsFalse(showSupplyCableSelectionMenuInvoked);
        Assert.IsFalse(swapCableInvoked);

        // Click on the supply cable in the scene
        taskHandler.OnCableReplace(expectedMountingTask);

        Assert.IsTrue(cableMountingTaskSelectedInvoked);
        Assert.IsTrue(showSupplyCableSelectionMenuInvoked);

        // Reset event states before selecting the cable on menu
        cableMountingTaskSelectedInvoked = false;
        previewCableInvoked = false;

        Assert.IsFalse(swapCableInvoked);

        const MountableName newMountableName = MountableName.LightToGangA;
        // Select a new cable route on the menu
        taskHandler.OnMountableSelected(newMountableName);

        Assert.IsTrue(swapCableInvoked);
        Assert.IsFalse(cableMountingTaskSelectedInvoked);
        Assert.IsFalse(previewCableInvoked);
    }

    private IEnumerator SelectSupplyCableFromMenu(Task selectedTask, MountableName selectedMountableName)
    {
        Assert.IsFalse(mountableUpdatedInvoked);
        Assert.IsFalse(cableMountingTaskSelectedInvoked);
        Assert.IsFalse(previewCableInvoked);
        Assert.IsFalse(swapCableInvoked);

        // Simulate selecting the task tab in Supply Cable to Boxes menu
        taskHandler.OnMountingTaskClick(selectedTask);
        // Simulate selecting a cable route in Supply Cable to Boxes menu
        taskHandler.OnMountableSelected(selectedMountableName);
        yield return null;

        Assert.IsTrue(mountableUpdatedInvoked);
        Assert.IsTrue(cableMountingTaskSelectedInvoked);
        Assert.IsTrue(previewCableInvoked);
        Assert.IsFalse(swapCableInvoked);

        Assert.AreEqual(selectedMountableName, currentMountableName);
    }

    private IEnumerator MountBoxThroughMenuForFirstTime(
        Task selectedTask, MountableName firstMountableSelection, BoxMountingTask expectedMountingTask)
    {
        yield return SelectBoxMountingTaskAndBoxFromMenu(selectedTask, firstMountableSelection);
        Assert.AreEqual(expectedMountingTask, currentBoxMountingTask);

        // Select a random LocationOption to mount
        MountLocation selectedMountLocation = expectedMountingTask.LocationOptions[1];
        // Spawn the box Mountable and link it to MountLocation
        Mountable spawnedBox = equipmentFactory.Spawn(currentMountableName).GetComponentInChildren<Mountable>();
        selectedMountLocation.MountedItem = spawnedBox;
        yield return null;

        // Artificially mount the test box at the selected location to finalize mounting task
        taskHandler.OnEquipmentMounted(selectedMountLocation);

        Assert.IsTrue(taskCompletedInvoked);
        Assert.AreEqual(Task.MountGangBox, currentTask);
    }

    private IEnumerator SelectBoxMountingTaskAndBoxFromMenu(Task selectedTask, MountableName selectedMountableName)
    {
        Assert.IsFalse(mountableUpdatedInvoked);
        Assert.IsFalse(swapMountableInvoked);

        // Simulate selecting the task tab in the Select & Mount Box menu
        taskHandler.OnMountingTaskClick(selectedTask);
        // Simulate selecting a box in the Select & Mount Box menu
        taskHandler.OnMountableSelected(selectedMountableName);
        yield return null;

        Assert.IsTrue(mountableUpdatedInvoked);
        Assert.IsFalse(swapMountableInvoked);
        Assert.IsTrue(previewingMountLocationsInvoked);
        Assert.IsFalse(taskCompletedInvoked);

        Assert.AreEqual(selectedMountableName, currentMountableName);
    }

    private void SetupEvents()
    {
        taskHandler.MountableUpdated.AddListener(mountableName =>
        {
            mountableUpdatedInvoked = true;
            currentMountableName = mountableName;
        });

        taskHandler.SwapMountable.AddListener((mountingTask, mountableName) =>
        {
            currentBoxMountingTask = mountingTask;
            currentMountableName = mountableName;
        });

        taskHandler.PreviewingMountLocations.AddListener(boxMountingTask =>
        {
            previewingMountLocationsInvoked = true;
            currentBoxMountingTask = boxMountingTask;
        });

        taskHandler.SwapMountable.AddListener((boxMountingTask, mountableName) =>
        {
            swapMountableInvoked = true;
            currentBoxMountingTask = boxMountingTask;
            currentMountableName = mountableName;
        });

        taskHandler.TaskCompleted.AddListener(task =>
        {
            taskCompletedInvoked = true;
            currentTask = task;
        });

        taskHandler.ShowEquipmentSelectionMenu.AddListener(task =>
        {
            showEquipmentSelectionMenuInvoked = true;
            currentTask = task;
        });

        taskHandler.CableMountingTaskSelected.AddListener(cableMountingTask =>
        {
            cableMountingTaskSelectedInvoked = true;
            currentCableMountingTask = cableMountingTask;
        });

        taskHandler.PreviewCable.AddListener(mountableName =>
        {
            previewCableInvoked = true;
            currentMountableName = mountableName;
        });

        taskHandler.SwapCable.AddListener(mountableName =>
        {
            swapCableInvoked = true;
            currentMountableName = mountableName;
        });

        taskHandler.ShowSupplyCableSelectionMenu.AddListener(task =>
        {
            showSupplyCableSelectionMenuInvoked = true;
            currentTask = task;
        });
    }
}
