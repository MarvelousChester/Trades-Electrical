using System.Collections;
using Cinemachine;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VARLab.TradesElectrical;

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

        camController.OnPreviewMountLocations(mountingTask);
        yield return new WaitForSeconds(0.5f);

        Assert.AreEqual(mountingTask.TaskPreviewCamera, cmBrain.ActiveVirtualCamera);
        Assert.AreEqual(DefaultZoomScale, recomposer.m_ZoomScale);

        MountLocation mountLocation = GameObject.Find("Location 1").GetComponent<MountLocation>();
        mountingTask.SelectedLocation = mountLocation;

        camController.OnPreviewMountable(mountingTask, false);
        yield return new WaitForSeconds(3);

        CinemachineVirtualCamera camLocation1 =
            GameObject.Find("Virtual Camera Location 1").GetComponent<CinemachineVirtualCamera>();
        Assert.AreEqual(camLocation1, cmBrain.ActiveVirtualCamera);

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

        camController.OnPreviewMountable(mountingTask, true);
        yield return new WaitForSeconds(1);

        CameraConfigurations configs = GameObject.Find("Waypoint 2").GetComponent<CameraConfigurations>();
        Assert.AreNotEqual(DefaultZoomScale, configs.CameraSettingsMap[mountingTask.TaskName].zoomScale);
        Assert.AreEqual(configs.CameraSettingsMap[mountingTask.TaskName].zoomScale, recomposer.m_ZoomScale);

        CinemachineVirtualCamera camLocation2 =
            GameObject.Find("Virtual Camera Location 2").GetComponent<CinemachineVirtualCamera>();
        Assert.AreEqual(camLocation2, cmBrain.ActiveVirtualCamera);

        camController.Reset();
        yield return new WaitForSeconds(1);
        Assert.AreEqual(DefaultZoomScale, recomposer.m_ZoomScale);
    }
}
