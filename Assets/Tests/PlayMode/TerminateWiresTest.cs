using System.Collections;
using Cinemachine;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VARLab.TradesElectrical;

public class TerminateWiresTest : MonoBehaviour
{

    // GO Task Handler Terminate
    private GameObject correctOrb;
    private GameObject correctFinalizedWire;
    private TerminateCableTask lightBoxTask;
    private WireSubTask bondWireSubTask;
    private TerminateCableTaskHandler taskHandler;
    private CinemachineBrain cmBrain;
    private const string testScenePath = "Assets/Tests/PlayMode/TestScenes/TerminateTest.unity";
    
    [UnitySetUp]
    [Category("BuildServer")]
    public IEnumerator BeforeTest()
    {
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(testScenePath, new LoadSceneParameters(LoadSceneMode.Single));
        taskHandler = GameObject.Find("TerminateCableHandler").GetComponent<TerminateCableTaskHandler>();
        lightBoxTask = GameObject.Find("Light Box").GetComponent<TerminateCableTask>();
        foreach (WireSubTask subTask in lightBoxTask.Wires)
        {
            if (subTask.name == "Bond")
            {
                bondWireSubTask = subTask;
                break;
            }
        }
        cmBrain = Camera.main.GetComponent<CinemachineBrain>();

    }

    /// <see cref="taskHandler.SetEnabledTaskWires"/> 
    /// Expected Result: Wire enabled, TODO: Change it to check if collider enabled instead of gameobject itself when changes above ref made
    ///                  backend task set to expected task of TerminateLightBox
    ///                  camera is currently set to task camera
    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator StartTerminateTask()
    {
        taskHandler.OnTerminateTaskSelected(lightBoxTask.TaskName);
        yield return null;
        
        Assert.IsTrue(bondWireSubTask.isActiveAndEnabled);
        Assert.AreEqual(taskHandler.CurrentTask, Task.TerminateLightBox);
        yield return null;
        Assert.AreEqual(cmBrain.ActiveVirtualCamera,lightBoxTask.TaskViewCamera);
        
    }
    

    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator TerminateWire()
    {
        // Get Bond Wire For Test
        taskHandler.OnTerminateTaskSelected(lightBoxTask.TaskName);
        taskHandler.WireSelected(bondWireSubTask);
        yield return null;

        Assert.AreEqual(bondWireSubTask,lightBoxTask.SelectedWire);
        Assert.AreEqual(TerminateTaskStatus.Editing, lightBoxTask.Status);
        
        CheckOrbEnabled();
        taskHandler.OrbSelected(bondWireSubTask.CorrectOrb);
        yield return null;
        CheckOrbDisabled();
        
        Debug.Log("Checking if backend data saved information for bond with terminated wire");
        Assert.AreEqual( bondWireSubTask.CorrectOrb, bondWireSubTask.SelectedOrb);
        Assert.AreEqual(bondWireSubTask, lightBoxTask.WireBeingPlaced);
        Assert.AreEqual(bondWireSubTask.Type, lightBoxTask.WireBeingPlaced.Type);
        
        Debug.Log("Checking If anchor object knows which wire is being anchor to its position");
        Assert.AreEqual(bondWireSubTask.SelectedOrb.wirePositionToMountWireOn.AnchoredWired, 
            bondWireSubTask);  
        Assert.AreEqual(bondWireSubTask.SelectedOrb.wirePositionToMountWireOn.AnchoredWired.Type, 
            bondWireSubTask.Type);
        
        // TODO don't have a status to indicate if tidy it, terminated, left hanging within the bond wire sub task. This Should be in the Orb Location or Wire Anchor
        Debug.Log("Check if the wire terminated version of object on");
        Assert.IsFalse(taskHandler.IsDoingSubTask);
        Assert.IsFalse(bondWireSubTask.isActiveAndEnabled);
        Assert.IsTrue(bondWireSubTask.WireAnchoredTo.gameObject.activeSelf);

    }
    
    [UnityTest]
    [Category("BuildServer")]
    public IEnumerator EditTerminatedWire()
    {
        taskHandler.OnTerminateTaskSelected(lightBoxTask.TaskName);
        taskHandler.WireSelected(bondWireSubTask);
        yield return null;
        taskHandler.OrbSelected(bondWireSubTask.CorrectOrb);
        yield return null;

        WireSubTask originalWire = bondWireSubTask.WireAnchoredTo.AnchoredWired;
        taskHandler.ReplaceWire(bondWireSubTask);
        yield return null;

        CheckOrbEnabled();

        TerminateCableLocation oldLocation = bondWireSubTask.SelectedOrb;
        
        TerminateCableLocation newTerminateLocation 
            = bondWireSubTask.OrbOptions[0] == oldLocation ? bondWireSubTask.OrbOptions[1] : bondWireSubTask.OrbOptions[0];
 
        taskHandler.OrbSelected(newTerminateLocation);
        yield return null;
        CheckOrbDisabled();
        Debug.Log("Checking old wire disabled and new wire data saved");
        Assert.AreEqual(newTerminateLocation, bondWireSubTask.SelectedOrb);
        Assert.AreEqual(bondWireSubTask.WireAnchoredTo.AnchoredWired, newTerminateLocation.wirePositionToMountWireOn.AnchoredWired);
        Assert.IsFalse(originalWire.gameObject.activeSelf);
        
    }

    private void CheckOrbEnabled()
    {
        foreach (var orb in bondWireSubTask.OrbOptions)
        {
            Assert.IsTrue(orb.gameObject.activeSelf);
        }
    }

    private void CheckOrbDisabled()
    {
        foreach (var orb in bondWireSubTask.OrbOptions)
        {
            Assert.IsFalse(orb.gameObject.activeSelf);
        }
    }
}
