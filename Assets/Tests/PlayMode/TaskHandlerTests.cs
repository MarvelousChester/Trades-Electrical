using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

public class TaskHandlerTests
{
    private GameObject objMenu;
    private GeneralContractorFeedbackController uiController;
    private VisualElement rootContainer;

    BoxMountingTask mountingTask;
    GameObject systemsPrefab;
    GameObject mountingTasksPrefab;
    GameObject mountBox;

    MountLocation locationOptionsCorrect;
    MountLocation locationOptionsIncorrect;
    MountableName boxOptionsCorrect;
    MountableName boxOptionsIncorrect;

    [UnitySetUp]
    public IEnumerator BeforeTest()
    {
        PanelSettings pannelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        VisualTreeAsset uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/ContractorFeedbackWindow.uxml");
        objMenu = new("Contractor Feedback Dialog Test");
        UIDocument uiDoc = objMenu.AddComponent<UIDocument>();
        SerializedObject soUiDoc = new(uiDoc);
        soUiDoc.FindProperty("m_PanelSettings").objectReferenceValue = pannelSettings;
        soUiDoc.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        soUiDoc.ApplyModifiedProperties();
        systemsPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Systems.prefab");
        mountingTasksPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Mounting/Mounting Tasks.prefab");

        uiController = objMenu.AddComponent<GeneralContractorFeedbackController>();
        rootContainer = uiDoc.rootVisualElement;
        uiController.gameObject.SetActive(true);
        yield return null;
    }

        [Test]
        public void CompareLocationAndBoxTypeLightBoxTest()
        {

            mountBox = mountingTasksPrefab.transform.Find("Mount Light Box Task").gameObject;
            locationOptionsCorrect = mountingTasksPrefab.transform.Find("Location Options")
            .transform.Find("Centre of Room")
            .gameObject.GetComponent<MountLocation>(); //Correct Location
            
            locationOptionsIncorrect = mountingTasksPrefab.transform.Find("Location Options")
            .transform.Find("Behind Vanity")
            .gameObject.GetComponent<MountLocation>(); //Incorrect Location

            mountingTask = mountBox.GetComponent<BoxMountingTask>();

            boxOptionsCorrect = MountableName.OctagonalBracketBox; //Correct Box Type
            boxOptionsIncorrect = MountableName.SquareBox; //Incorrect Box Type

            Assert.AreEqual(mountingTask.CorrectLocation, locationOptionsCorrect);
            Assert.AreNotEqual(mountingTask.CorrectLocation, locationOptionsIncorrect);

            Assert.AreEqual(mountingTask.CorrectMountable, boxOptionsCorrect); 
            Assert.AreNotEqual(mountingTask.CorrectMountable, boxOptionsIncorrect);

        }


}
