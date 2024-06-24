using System.Collections;
using Cinemachine;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VARLab.TradesElectrical;
using Task = VARLab.TradesElectrical.Task;

public class CameraControllerTests
{
    private CameraController camController;
    private CinemachineBrain cmBrain;
    private CinemachineVirtualCamera povCam;
    private CinemachineRecomposer recomposer;

    private const float DefaultZoomScale = 1f;

    [UnitySetUp]
    public IEnumerator BeforeTest()
    {
        const string testScenePath = "Assets/Tests/PlayMode/TestScenes/CameraControllerTest.unity";
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
            testScenePath, new LoadSceneParameters(LoadSceneMode.Single));

        camController = GameObject.Find("Navigation Handler").GetComponent<CameraController>();
        cmBrain = Camera.main.GetComponent<CinemachineBrain>();
        povCam = GameObject.Find("POV Camera").GetComponent<CinemachineVirtualCamera>();
        recomposer = povCam.GetComponent<CinemachineRecomposer>();
        yield return null;
    }

    [TearDown]
    public void AfterTest()
    {
        SceneManager.UnloadSceneAsync("CameraControllerTest");
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator PreviewMountLocationsAndMountableTest()
    {
        Assert.AreEqual(povCam, cmBrain.ActiveVirtualCamera);

        GameObject gangBoxTaskObj = GameObject.Find("Mount Gang Box Task");
        BoxMountingTask mountingTask = gangBoxTaskObj.GetComponent<BoxMountingTask>();

        camController.CurrentTask = Task.MountGangBox;
        camController.OnPreviewMountLocations(mountingTask);
        yield return new WaitForSeconds(0.5f);

        Assert.AreEqual(mountingTask.TaskPreviewCamera, cmBrain.ActiveVirtualCamera);
        Assert.AreEqual(DefaultZoomScale, recomposer.m_ZoomScale);

        MountLocation mountLocation = GameObject.Find("Location 1").GetComponent<MountLocation>();
        camController.CurrentTask = Task.MountGangBox;
        camController.OnPreviewMountable(mountLocation);
        yield return new WaitForSeconds(3);
        Assert.AreEqual(povCam, cmBrain.ActiveVirtualCamera);

        CameraConfigurations configs = GameObject.Find("Waypoint 1").GetComponent<CameraConfigurations>();
        Assert.AreNotEqual(1, configs.CameraSettingsMap[mountingTask.TaskName].zoomScale);
        Assert.AreEqual(configs.CameraSettingsMap[mountingTask.TaskName].zoomScale, recomposer.m_ZoomScale);
        
        camController.OnPreviewComplete();
        yield return new WaitForSeconds(1);
        Assert.AreEqual(DefaultZoomScale, recomposer.m_ZoomScale);
    }

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator PreviewEditingMountableTest()
    {
        Assert.AreEqual(povCam, cmBrain.ActiveVirtualCamera);
        Assert.AreEqual(DefaultZoomScale, recomposer.m_ZoomScale);

        GameObject fanBoxTaskObj = GameObject.Find("Mount Fan Box Task");
        BoxMountingTask mountingTask = fanBoxTaskObj.GetComponent<BoxMountingTask>();
        mountingTask.SelectedLocation = GameObject.Find("Location 2").GetComponent<MountLocation>();
        Mountable dummyMountable = new GameObject("Dummy Mountable").AddComponent<Mountable>();
        dummyMountable.transform.position = mountingTask.SelectedLocation.transform.position;
        mountingTask.SelectedMountable = dummyMountable;

        camController.OnPreviewMountable(mountingTask);
        yield return new WaitForSeconds(1);

        CameraConfigurations configs = GameObject.Find("Waypoint 2").GetComponent<CameraConfigurations>();
        Assert.AreNotEqual(DefaultZoomScale, configs.CameraSettingsMap[mountingTask.TaskName].zoomScale);
        Assert.AreEqual(configs.CameraSettingsMap[mountingTask.TaskName].zoomScale, recomposer.m_ZoomScale);
        Assert.AreEqual(povCam, cmBrain.ActiveVirtualCamera);

        camController.Reset();
        yield return new WaitForSeconds(1);
        Assert.AreEqual(DefaultZoomScale, recomposer.m_ZoomScale);
    }
}
