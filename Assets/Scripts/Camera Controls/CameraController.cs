using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VARLab.Navigation.PointClick;

namespace VARLab.TradesElectrical
{
    [RequireComponent(typeof(PointClickNavigation))]
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private TaskHandler taskHandler;
        [SerializeField] private Waypoint startingWaypoint;
        [SerializeField] private Transform defaultLookAtTarget;

        /// <summary>
        /// Set by:
        /// <see cref="ConfirmSelectionMenuController.confirmButtonPressed"/>
        /// <see cref="ConfirmSelectionMenuController.redoButtonPressed"/>
        /// </summary>
        public bool IsPreviewing
        {
            get => isPreviewing;
            set
            {
                isPreviewing = value;
                foreach (var waypoint in waypoints)
                {
                    // Disable waypoints when previewing a mountable
                    waypoint.Marker.gameObject.SetActive(!isPreviewing);
                }
            }
        }

        private PointClickNavigation navHandler;
        private const float DefaultZoomScale = 1f;
        private Waypoint currentWaypoint = null;
        private CinemachineVirtualCamera povCamera;
        private CinemachineRecomposer recomposer;
        private readonly Dictionary<MountLocation, Waypoint> closestWaypointMap = new();
        private bool isPreviewing = false;
        private Waypoint[] waypoints;
        private MountLocation[] locations;

        private void Start()
        {
            navHandler = GetComponent<PointClickNavigation>();

            waypoints = FindObjectsByType<Waypoint>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            locations = FindObjectsByType<MountLocation>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            SortClosestWaypoints();

            currentWaypoint = startingWaypoint;
            Vector3 startingWpPos = startingWaypoint.transform.position;
            Vector3 playerPos =
                new(startingWpPos.x, navHandler.Player.transform.position.y, startingWpPos.z);
            navHandler.Player.transform.position = playerPos;

            WebGLCameraSensitivityHack();
            povCamera = navHandler.PovCam;
            recomposer = povCamera.GetComponent<CinemachineRecomposer>();
        }

        /// <summary>
        /// Invoked by <see cref="TaskHandler.previewingMountLocations"/>
        /// </summary>
        public void OnPreviewMountLocations()
        {
            if (taskHandler.CurrentTask == Task.None) { return; }

            if (currentWaypoint.TryGetComponent(out CameraConfigurations configs))
            {
                CameraSettings settings = configs.CameraSettingsMap[taskHandler.CurrentTask];
                navHandler.LookAt(settings.lookAtTarget);
                StartCoroutine(UpdateZoomSmoothly(settings.zoomScale));
            }
        }

        /// <summary>
        /// Invoked by <see cref="EquipmentMounter.previewMounting"/>
        /// </summary>
        /// <param name="mountLocation">Mounted location</param>
        public void OnPreviewMountable(MountLocation mountLocation)
        {
            IsPreviewing = true;
            Waypoint closestWp = closestWaypointMap[mountLocation];
            if (currentWaypoint != closestWp)
            {
                navHandler.Walk(closestWp);
                navHandler.LookAtAfterWalking = mountLocation.transform;
            }
            else
            {
                navHandler.LookAt(mountLocation.transform);
            }
        }

        /// <summary>
        /// Invoked by <see cref="PointClickNavigation.WalkStarted"/>
        /// </summary>
        /// <param name="destination">Destination waypoint</param>
        public void OnWalkStart(Waypoint destination)
        {
            currentWaypoint = destination;
            if (taskHandler.CurrentTask != Task.None &&
                currentWaypoint.TryGetComponent(out CameraConfigurations configs))
            {
                CameraSettings settings = configs.CameraSettingsMap[taskHandler.CurrentTask];
                if (!IsPreviewing)
                {
                    navHandler.LookAtAfterWalking = settings.lookAtTarget;
                }
                StartCoroutine(UpdateZoomSmoothly(settings.zoomScale, 0.1f));
            }
        }

        /// <summary>
        /// Invoked by <see cref="PointClickNavigation.WalkCompleted"/>
        /// </summary>
        public void OnWalkCompleted()
        {
            navHandler.LookAtAfterWalking = null;
        }

        /// <summary>
        /// Invoked by <see cref="TaskHandler.taskCompleted"/>
        /// Invoked by <see cref="ItemSelectionMenuController.closeButtonPressed"/>
        /// </summary>
        public void ResetCamera()
        {
            StartCoroutine(UpdateZoomSmoothly(DefaultZoomScale));
        }

        private void SortClosestWaypoints()
        {
            SortedList<float, Waypoint> sortedWaypoints = new();

            foreach (MountLocation loc in locations)
            {
                foreach (Waypoint waypoint in waypoints)
                {
                    float distance = Vector3.Distance(waypoint.transform.position, loc.transform.position);
                    sortedWaypoints.Add(distance, waypoint);
                }
                closestWaypointMap.Add(loc, sortedWaypoints.Values[0]);
                sortedWaypoints.Clear();
            }
        }

        /// <summary>
        /// Smoothly change current zoom scale to a given value within a given time duration
        /// </summary>
        /// <param name="newZoomScale">Desired camera zoom scale</param>
        /// <param name="duration">Duration in seconds</param>
        /// <returns></returns>
        private IEnumerator UpdateZoomSmoothly(float newZoomScale, float duration = 0.5f)
        {
            float elapsedTime = 0f;
            float startZoom = recomposer.m_ZoomScale;
            float endZoom = newZoomScale;

            while (recomposer.m_ZoomScale != endZoom)
            {
                elapsedTime += Time.deltaTime;
                float percentageCompleted = elapsedTime / duration;
                recomposer.m_ZoomScale = Mathf.Lerp(startZoom, endZoom, percentageCompleted);

                yield return null;
            }
        }

        /// <summary>
        /// TODO: Find a proper way to fix the camera sensitivity
        /// </summary>
        private void WebGLCameraSensitivityHack()
        {
            CinemachinePOV cmPov = navHandler.PovCam.GetCinemachineComponent<CinemachinePOV>();
#if UNITY_EDITOR
            cmPov.m_VerticalAxis.m_MaxSpeed = 450f;
            cmPov.m_HorizontalAxis.m_MaxSpeed = 450f;
#else
            cmPov.m_VerticalAxis.m_MaxSpeed = 150f;
            cmPov.m_HorizontalAxis.m_MaxSpeed = 150f;
#endif
        }
    }
}
