using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VARLab.TradesElectrical;

public class AnimationTrigger
{
    private GameObject mountable;
    private GameObject mountingAnimator;
    private MountLocation location;
    private MountingAnimationHandler mountingAnimatorHandler;
    private EquipmentMounter equipmentMounter;
    private GameObject fanBox;
    private GameObject mountLocation;
    private string testScenePath;

    [UnitySetUp]
    [Category("BuildServer")] 
    public IEnumerator BeforeTest()
    {
        testScenePath = "Assets/Tests/PlayMode/TestScenes/AnimationTest.unity";
        // Animator Object
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(testScenePath, new LoadSceneParameters(LoadSceneMode.Additive));
        mountingAnimator = GameObject.Find("MountingAnimator");
        mountingAnimatorHandler = mountingAnimator.GetComponent<MountingAnimationHandler>();
        // Add Mountable Object
        mountable = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Equipment/Fan Box.prefab");
        fanBox = Object.Instantiate(mountable);

        location = GameObject.Find("MountLocation").GetComponent<MountLocation>();
        
        location.MountedItem = fanBox.GetComponentInChildren<Mountable>();
        yield return null;
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        yield return SceneManager.UnloadSceneAsync(testScenePath);
    }

    [Category("BuildServer")] 
    [UnityTest]
    public IEnumerator MountableDrillTriggerAnimationTest()
    {
        mountingAnimatorHandler.TriggerDrillAnimation(location);
        yield return null;
        Assert.IsNotNull(location.MountedItem.gameObject.GetComponent<Animator>());
    }
}
