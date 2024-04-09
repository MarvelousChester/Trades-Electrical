using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using VARLab.Navigation.PointClick;
using VARLab.TradesElectrical;

public class CameraConfigurationsEditorTests
{
    private CameraConfigurationsEditor editor;
    private CameraConfigurations cameraConfigs;
    private readonly List<Waypoint> waypoints = new();
    private readonly List<WaypointCollection> waypointCollections = new();

    [UnitySetUp]
    public IEnumerator BeforeTest()
    {
        GameObject itemPlacementRootObj = new("Item Placement Bathroom");
        LocationMarker locationMarker = itemPlacementRootObj.AddComponent<LocationMarker>();
        SerializedObject locMarkerSO = new(locationMarker);
        locMarkerSO.FindProperty("location").enumValueIndex = (int)ItemLocation.Bathroom;
        locMarkerSO.ApplyModifiedProperties();

        GameObject itemCollectionObj = new("Device Boxes Bathroom");
        itemCollectionObj.transform.parent = itemPlacementRootObj.transform;

        GameObject boxOptionObj = new("Fixture Box Option");
        boxOptionObj.transform.parent = itemCollectionObj.transform;
        boxOptionObj.AddComponent<Item>();

        itemCollectionObj.AddComponent<ItemCollection>();
        cameraConfigs = itemCollectionObj.AddComponent<CameraConfigurations>();
        editor = (CameraConfigurationsEditor)Editor.CreateEditor(cameraConfigs);
        yield return null;
    }

    [TearDown]
    public void AfterTest()
    {
        waypoints.Clear();
        foreach (WaypointCollection collection in waypointCollections)
        {
            Object.DestroyImmediate(collection);
        }
        waypointCollections.Clear();
    }

    [UnityTest]
    public IEnumerator CreateWaypointsAndPressRefreshButtonTest()
    {
        Assert.AreEqual(0, cameraConfigs.CameraConfigList.Count);

        WaypointCollection collection = CreateWaypointContainer(ItemLocation.Bathroom);

        const int WaypointCount = 3;
        CreateWaypoints(WaypointCount, collection);
        editor.CreateInspectorGUI(); // Invokes editor Awake
        yield return null;
        Assert.AreEqual(0, cameraConfigs.CameraConfigList.Count);

        // Press Refresh Waypoints button to populate the list
        editor.OnRefreshButtonClick();
        yield return null;
        Assert.AreEqual(WaypointCount, cameraConfigs.CameraConfigList.Count);

        const int NewWaypointCount = 3;
        CreateWaypoints(NewWaypointCount, collection);
        // Press Refresh Waypoints button to populate the list
        editor.OnRefreshButtonClick();
        yield return null;
        Assert.AreEqual(WaypointCount + NewWaypointCount, cameraConfigs.CameraConfigList.Count);

        for (int i = 0; i < WaypointCount + NewWaypointCount; i++)
        {
            Assert.AreEqual(waypoints[i], cameraConfigs.CameraConfigList[i].waypoint);
        }
    }

    [UnityTest]
    public IEnumerator DestroyWaypointsAndFocusInspectorGUITest()
    {
        Assert.AreEqual(0, cameraConfigs.CameraConfigList.Count);

        WaypointCollection collection = CreateWaypointContainer(ItemLocation.Bathroom);

        const int WaypointCount = 5;
        CreateWaypoints(WaypointCount, collection);
        editor.CreateInspectorGUI(); // Invokes editor Awake
        yield return null;

        // Press Refresh Waypoints button to populate the list
        editor.OnRefreshButtonClick();
        yield return null;
        Assert.AreEqual(WaypointCount, cameraConfigs.CameraConfigList.Count);

        const int WaypointsToDestroy = 3;
        for (int i = 1; i <= WaypointsToDestroy; i++)
        {
            Object.DestroyImmediate(waypoints[WaypointCount - i].gameObject);
            yield return null;
        }

        editor.UpdateDataContainersTestAPI();
        yield return null;

        int remainingWaypointCount = WaypointCount - WaypointsToDestroy;
        Assert.AreEqual(remainingWaypointCount, cameraConfigs.CameraConfigList.Count);
    }

    [UnityTest]
    public IEnumerator CreateMultipleWaypointCollectionsWithSameLocationTest()
    {
        LogAssert.Expect(LogType.Error, "Detected multiple waypoint collections with the same location data!");
        yield return null;

        CreateWaypointContainer(ItemLocation.Bathroom);
        yield return null;

        CreateWaypointContainer(ItemLocation.Bathroom);
        yield return null;

        editor.UpdateDataContainersTestAPI();
        yield return null;
    }

    private void CreateWaypoints(int amount, WaypointCollection parent)
    {
        for (int i = 0; i < amount; i++)
        {
            GameObject waypointObj = new($"Waypoint {i}");
            waypointObj.transform.parent = parent.transform;
            Waypoint waypoint = waypointObj.AddComponent<Waypoint>();

            waypoints.Add(waypoint);
        }
    }

    private WaypointCollection CreateWaypointContainer(ItemLocation area)
    {
        GameObject waypointCollectionObj = new("Bathroom Waypoints");
        var wpCollection = waypointCollectionObj.AddComponent<WaypointCollection>();
        SerializedObject wpCollectionSO = new(wpCollection);
        wpCollectionSO.FindProperty("<LocatedArea>k__BackingField").enumValueIndex = (int)area;
        wpCollectionSO.ApplyModifiedProperties();

        waypointCollections.Add(wpCollection);
        return wpCollection;
    }
}
