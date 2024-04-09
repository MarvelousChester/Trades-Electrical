using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using VARLab.Navigation.PointClick;

namespace VARLab.TradesElectrical
{
#if UNITY_EDITOR
    [CustomEditor(typeof(CameraConfigurations))]
    public class CameraConfigurationsEditor : Editor
    {
        private enum ErrorCode
        {
            None,
            OutdatedList,
            FoundInvalidConfig,
            InvalidLocations,
        }

        private const string ConfigListPropertyPath = "<CameraConfigList>k__BackingField";
        private const string RefreshButtonName = "Refresh Waypoints";
        private CameraConfigurations camConfigs;
        private ItemCollection itemCollection;
        private ItemLocation locationOfItems;
        private readonly HashSet<ItemLocation> uniqueLocationValidator = new();
        private ErrorCode error;

        private void Awake()
        {
            camConfigs = (CameraConfigurations)target;
            itemCollection = camConfigs.GetComponent<ItemCollection>();
            locationOfItems = itemCollection.LocatedAreaNonCached;

            error = UpdateDataContainers();
        }

        public override void OnInspectorGUI()
        {
            if (GUILayout.Button(RefreshButtonName))
            {
                OnRefreshButtonClick();
            }

            string message;
            GUIStyle styleWarning = new();
            styleWarning.normal.textColor = Color.yellow;
            styleWarning.wordWrap = true;

            switch (error)
            {
                case ErrorCode.OutdatedList:
                    message = $"Found new waypoints. Click on {RefreshButtonName} to update the list.";
                    EditorGUILayout.LabelField(message, styleWarning);
                    break;

                case ErrorCode.FoundInvalidConfig:
                // Intentionally falling through to next case because the error message is similar

                case ErrorCode.InvalidLocations:
                    message = "Some invalid camera configuration(s) have been removed from the list. " +
                        "Please save the scene.";
                    EditorGUILayout.LabelField(message, styleWarning);
                    break;

                default:
                    GUIStyle styleInfo = new();
                    styleInfo.normal.textColor = Color.white;
                    styleInfo.wordWrap = true;

                    message = $"Do not manually edit this list. Only use {RefreshButtonName} button to update the list.";
                    EditorGUILayout.LabelField(message, styleInfo);
                    break;
            }

            DrawDefaultInspector();
        }

        // Made this public for testing purposes. If there is a way to make this private without breaking
        // tests, please go ahead.
        public void OnRefreshButtonClick()
        {
            RefreshWaypointList();
            error = ErrorCode.None;
        }

        // Made this public wrapper for testing purposes. If there is a way to make this private or remove it
        // without breaking tests, please go ahead.
        public void UpdateDataContainersTestAPI()
        {
            UpdateDataContainers();
        }

        private bool FindWaypoints(out Waypoint[] waypointCollection)
        {
            bool isAnyWaypointFound = false;
            waypointCollection = null;
            bool isDuplicateLocationsFound = false;
            uniqueLocationValidator.Clear();

            WaypointCollection[] wpCollections = FindObjectsByType<WaypointCollection>(FindObjectsSortMode.None);
            foreach (WaypointCollection wpCollection in wpCollections)
            {
                if (!uniqueLocationValidator.Add(wpCollection.LocatedArea))
                {
                    Debug.LogError("Detected multiple waypoint collections with the same location data!");
                    isDuplicateLocationsFound = true;
                    break;
                }

                if (wpCollection.LocatedArea == locationOfItems)
                {
                    waypointCollection = wpCollection.GetComponentsInChildren<Waypoint>();
                    if (waypointCollection != null) { isAnyWaypointFound = true; }
                }
            }

            if (isDuplicateLocationsFound)
            {
                waypointCollection = null;
                isAnyWaypointFound = false;
            }

            return isAnyWaypointFound;
        }

        private ErrorCode UpdateDataContainers()
        {
            ErrorCode ret = ErrorCode.None;
            camConfigs.WaypointInstanceSet.Clear();

            SerializedObject configsSO = new(camConfigs);
            SerializedProperty waypointList = configsSO.FindProperty(ConfigListPropertyPath);
            for (int i = waypointList.arraySize - 1; i >= 0; i--)
            {
                var configPerWaypoint = (CameraConfigPerWP)waypointList.GetArrayElementAtIndex(i).boxedValue;
                Waypoint wp = configPerWaypoint.waypoint;
                if (wp == null)
                {
                    ret = ErrorCode.FoundInvalidConfig;
                    camConfigs.CameraConfigList.RemoveAt(i);
                    waypointList.DeleteArrayElementAtIndex(i);
                    EditorUtility.SetDirty(camConfigs);
                }
                else if (wp.GetComponentInParent<WaypointCollection>().LocatedArea != locationOfItems)
                {
                    ret = ErrorCode.InvalidLocations;
                    waypointList.ClearArray();
                    camConfigs.CameraConfigList.Clear();
                    EditorUtility.SetDirty(camConfigs);
                    break;
                }
                else
                {
                    camConfigs.WaypointInstanceSet.Add(wp.GetInstanceID());
                }
            }

            if (FindWaypoints(out Waypoint[] waypoints))
            {
                foreach (Waypoint waypoint in waypoints)
                {
                    if (!camConfigs.WaypointInstanceSet.Contains(waypoint.GetInstanceID()))
                    {
                        ret = ErrorCode.OutdatedList;
                        break;
                    }
                }
            }

            return ret;
        }

        private void RefreshWaypointList()
        {
            UpdateDataContainers();

            if (!FindWaypoints(out Waypoint[] waypoints))
            {
                return;
            }

            foreach (Waypoint waypoint in waypoints)
            {
                if (camConfigs.WaypointInstanceSet.Add(waypoint.GetInstanceID()))
                {
                    CameraConfigPerWP config = new(waypoint);
                    camConfigs.CameraConfigList.Add(config);
                    EditorUtility.SetDirty(camConfigs);
                }
            }
        }
    }
#endif
}
