using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VARLab.StandardUILibrary;
using VARLab.TradesElectrical;

public class MeasurementSystemIntegrationTests
{
    private Item item;
    private VisualElement tooltipBody;
    private Label tooltipLabel;

    private const float ActualMarkerLength = 1.39f;

    [UnitySetUp]
    public IEnumerator BeforeTest()
    {
        // Create the item GameObject
        GameObject itemObj = new("Item Object");
        item = itemObj.AddComponent<Item>();
        itemObj.transform.position = new(0f, 1f, 0f);
        MeasurementMarkers markers = itemObj.AddComponent<MeasurementMarkers>();

        SerializedObject markersSo = new(markers);
        markersSo.FindProperty("downMarker.length").floatValue = ActualMarkerLength;
        markersSo.ApplyModifiedProperties();

        // Add Meshes GameObject with a Box Collider
        GameObject meshesObj = new("Meshes");
        meshesObj.transform.parent = itemObj.transform;
        meshesObj.AddComponent<BoxCollider>();
        meshesObj.SetActive(true);

        itemObj.SetActive(true);
        yield return null;

        // Create a Main Camera
        GameObject mainCamObj = new("Main Camera");
        mainCamObj.transform.position = new(0f, 0f, 2f);
        mainCamObj.transform.LookAt(itemObj.transform, Vector3.up);
        Camera cam = mainCamObj.AddComponent<Camera>();
        cam.tag = "MainCamera";
        mainCamObj.SetActive(true);

        // Create Measurement System GameObject
        GameObject measurementSysObj = new("Measurement System");

        // Create reference Line Renderer GameObject
        GameObject lineRefObj = new("Line Renderer Reference");
        lineRefObj.transform.parent = measurementSysObj.transform;
        LineRenderer lineRenderer = lineRefObj.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = 0.03f;
        lineRenderer.endWidth = 0.03f;
        lineRefObj.SetActive(false);

        // Create the Tooltip GameObject and add UIDocument component
        GameObject tooltipObj = new("Tooltip");
        tooltipObj.transform.parent = measurementSysObj.transform;
        UIDocument uiDoc = tooltipObj.AddComponent<UIDocument>();

        SerializedObject uiDocSo = new(uiDoc);
        PanelSettings pannelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(
            "Assets/UI Toolkit/Panel Settings.asset");
        VisualTreeAsset uxmlTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
            "Assets/UI Toolkit/Tooltip.uxml");
        uiDocSo.FindProperty("m_PanelSettings").objectReferenceValue = pannelSettings;
        uiDocSo.FindProperty("sourceAsset").objectReferenceValue = uxmlTemplate;
        uiDocSo.ApplyModifiedProperties();

        VisualElement tooltipRoot = uiDoc.rootVisualElement;
        tooltipBody = tooltipRoot.Q<VisualElement>("Tooltip");
        tooltipLabel = tooltipRoot.Q<Label>();

        // Add TooltipSimple component
        TooltipSimple tooltipSimple = tooltipObj.AddComponent<TooltipSimple>();
        SerializedObject tooltipSo = new(tooltipSimple);
        tooltipSo.FindProperty("_margin").intValue = 70;
        tooltipSo.ApplyModifiedProperties();

        measurementSysObj.AddComponent<MeasurementSystem>();
        measurementSysObj.SetActive(true);
        yield return null;
    }

    [UnityTest]
    public IEnumerator ShowAndHideMeasurementsTest()
    {
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, tooltipBody.style.display);

        item.DisplayMeasurementMarkers?.Invoke(item.GetComponent<MeasurementMarkers>());
        yield return null;

        Assert.IsNotNull(GameObject.Find("Measurement Marker Line"));
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.Flex, tooltipBody.style.display);

        StringAssert.Contains(ActualMarkerLength.ToString(), tooltipLabel.text);

        item.HideMeasurementMarkers?.Invoke();
        yield return null;

        Assert.IsNull(GameObject.Find("Measurement Marker Line"));
        Assert.AreEqual((StyleEnum<DisplayStyle>)DisplayStyle.None, tooltipBody.style.display);
    }
}
