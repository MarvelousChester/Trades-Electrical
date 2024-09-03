using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using VARLab.CORECinema;
using VARLab.Navigation.PointClick;

namespace VARLab.TradesElectrical
{
    public class CameraController : MonoBehaviour
    {
        private enum State
        {
            None,
            PreviewMountLocation,
            PreviewMountableFresh,
            PreviewMountableEdit,
        }

        [SerializeField] private PointClickNavigation navHandler;
        [SerializeField] private Waypoint startingWaypoint;
        [SerializeField] private Transform defaultLookAtTarget;
        [field: SerializeField, Header("Events")] public UnityEvent PreviewingMountable { get; private set; } = new();

        /// <summary>
        /// Set by <see cref="TaskHandler.CurrentTaskUpdated"/>
        /// </summary>
        private Task currentTask = Task.None;

        private const float DefaultZoomScale = 1f;

        private Waypoint currentWaypoint;
        private CinemachineVirtualCamera povCamera;
        private CinemachineRecomposer recomposer;
        private readonly Dictionary<Transform, Waypoint> closestWaypointMap = new();
        private Waypoint[] waypoints;
        private MountLocation[] locations;
        private MountingTask[] mountingTasks;
        private CinemachineCameraPriorityManager camPriorityManager;
        private CinemachineBrain cmBrain;
        private State currentState = State.None;
        private MountingTask currentMountingTask;
        private MountLocation currentMountLocation;
        private bool isMountableEditing;
        private bool isZoomAdjusting;

        private void Start()
        {
            navHandler.CameraPanSensitivity = 2f;

            waypoints = FindObjectsByType<Waypoint>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            locations = FindObjectsByType<MountLocation>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            mountingTasks = FindObjectsByType<MountingTask>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            SortClosestWaypoints();

            currentWaypoint = startingWaypoint;
            Vector3 startingWpPos = startingWaypoint.transform.position;
            Vector3 playerPos =
                new(startingWpPos.x, navHandler.Player.transform.position.y, startingWpPos.z);
            navHandler.Player.transform.position = playerPos;
            povCamera = navHandler.PovCam;
            recomposer = povCamera.GetComponent<CinemachineRecomposer>();

            camPriorityManager = Camera.main.GetComponent<CinemachineCameraPriorityManager>();
            cmBrain = Camera.main.GetComponent<CinemachineBrain>();
        }

        /// <summary>
        /// Invoked by <see cref="TaskHandler.PreviewingMountLocations"/>
        /// </summary>
        public void OnPreviewMountLocations(MountingTask mountingTask)
        {
            currentTask = mountingTask.TaskName;
            if (currentTask == Task.None) { return; }
            SetWaypointVisibility(false);

            currentState = State.PreviewMountLocation;
            currentMountingTask = mountingTask;

            navHandler.LookAtTarget = defaultLookAtTarget;
            CinemachineVirtualCamera locationPreviewCam = mountingTask.TaskPreviewCamera;
            Waypoint closestWp = closestWaypointMap[locationPreviewCam.transform];
            if (currentWaypoint != closestWp)
            {
                currentWaypoint = closestWp;
                camPriorityManager.ActivateCamera(currentMountingTask.TaskPreviewCamera);
                StartCoroutine(WaitForBlendComplete());
            }
            else
            {
                navHandler.LookAt(defaultLookAtTarget);
                camPriorityManager.ActivateCamera(currentMountingTask.TaskPreviewCamera);
            }
        }

        /// <summary>
        /// Invoked by <see cref="BoxMounter.previewMounting"/>
        /// </summary>
        public void OnPreviewMountable(MountingTask mountingTask, bool isEditing)
        {
            currentTask = mountingTask.TaskName;
            MountLocation mountLocation = ((BoxMountingTask)mountingTask).SelectedLocation;
            currentState = isEditing ? State.PreviewMountableEdit : State.PreviewMountableFresh;
            currentMountLocation = mountLocation;
            currentMountingTask = mountingTask;

            camPriorityManager.ActivateCamera(mountLocation.CameraPosition != null 
                ? mountLocation.CameraPosition
                : povCamera);
            
            Waypoint closestWp = closestWaypointMap[mountLocation.transform];
            if (currentWaypoint != closestWp)
            {
                navHandler.LookAtTarget = mountLocation.transform;
                navHandler.Walk(closestWp);
            }
            else
            {
                closestWp.TryGetComponent(out CameraConfigurations configs);
                CameraSettings settings = configs.CameraSettingsMap[currentMountingTask.TaskName];
                StartCoroutine(UpdateZoomSmoothly(settings.zoomScale));
                navHandler.LookAt(mountingTask.SelectedMountable.transform);

                if (currentState == State.PreviewMountableFresh)
                {
                    PreviewingMountable?.Invoke();
                }
            }
        }

        /// <summary>
        /// Invoked by <see cref="TaskHandler.previewingCableSelection"/>
        /// </summary>
        public void OnPreviewCable(CableMountingTask mountingTask)
        {
            // TODO: Calling this for demo purposes only. Implement OnPreviewCable() as necessary.
            OnPreviewMountLocations(mountingTask);
        }
        
        /// <summary>
        /// Invoked by <see cref="TerminateCableTaskHandler.OnTerminateTaskSelected"/>
        /// </summary>
        public void OnPreviewTerminateBox(TerminateCableTask terminateCable)
        {
            camPriorityManager.ActivateCamera(terminateCable.TaskViewCamera != null 
                ? terminateCable.TaskViewCamera
                : povCamera);
        }

        /// <summary>
        /// Invoked by:
        /// <see cref="ConfirmSelectionMenuController.InstallConfirmButtonPressed"/>
        /// <see cref="ConfirmSelectionMenuController.PreviewConfirmButtonPressed"/>
        /// </summary>
        public void OnPreviewComplete()
        {
            SetWaypointVisibility(true);
            camPriorityManager.ActivateCamera(povCamera);
            Reset();
        }

        private void SetWaypointVisibility(bool shouldVisible)
        {
            foreach (var waypoint in waypoints)
            {
                // Disable waypoints when previewing a mountable
                waypoint.Marker.gameObject.SetActive(shouldVisible);
            }
        }

        /// <summary>
        /// Invoked by <see cref="PointClickNavigation.WalkStarted"/>
        /// </summary>
        /// <param name="destination">Destination waypoint</param>
        public void OnWalkStart(Waypoint destination)
        {
            currentWaypoint = destination;

            CameraSettings settings;
            settings.zoomScale = 1;
            currentWaypoint.TryGetComponent(out CameraConfigurations configs);
            
            if (currentState == State.PreviewMountLocation)
            {
                camPriorityManager.ActivateCamera(currentMountingTask.TaskPreviewCamera);
            }
            else if (currentState == State.PreviewMountableFresh)
            {
                settings = configs.CameraSettingsMap[currentTask];
            }
            else if (currentState == State.PreviewMountableEdit)
            {
                settings = configs.CameraSettingsMap[currentMountingTask.TaskName];
            }

            StartCoroutine(UpdateZoomSmoothly(settings.zoomScale));
        }

        /// <summary>
        /// Invoked by <see cref="PointClickNavigation.WalkCompleted"/>
        /// </summary>
        /// <param name="destination">Destination waypoint</param>
        public void OnWalkComplete(Waypoint destination)
        {
            if (currentState == State.PreviewMountableFresh)
            {
                PreviewingMountable?.Invoke();
            }
        }

        public void OnCameraActivated(ICinemachineCamera incoming, ICinemachineCamera outgoing)
        {
            if (!currentMountingTask || !currentMountLocation) { return; }

            if (povCamera == (CinemachineVirtualCamera)incoming)
            {
                navHandler.LookAt(currentMountLocation.transform);
            }
        }

        /// <summary>
        /// Invoked by <see cref="TaskHandler.taskCompleted"/>
        /// Invoked by <see cref="ItemSelectionMenuController.MenuDiscarded"/>
        /// </summary>
        public void Reset()
        {
            StartCoroutine(UpdateZoomSmoothly(DefaultZoomScale));
            navHandler.LookAtTarget = null;
            currentState = State.None;
            currentMountingTask = null;
            currentMountLocation = null;
            isMountableEditing = false;
        }

        /// <summary>
        /// Invoked by <see cref="EditMountedObject.hideEditDialog"/>
        /// </summary>
        public void OnEditDialogClose()
        {
            if (!isMountableEditing)
            {
                camPriorityManager.ActivateCamera(povCamera);
                Reset();
            }
        }

        public void OnMountableEdit()
        {
            isMountableEditing = true;
        }

        public void OnMountableEditExit()
        {
            isMountableEditing = false;
        }

        private void OnBlendComplete()
        {
            if (currentState == State.PreviewMountLocation)
            {
                Vector3 wpPos = currentWaypoint.transform.position;
                Vector3 playerPos = new(wpPos.x, navHandler.Player.transform.position.y, wpPos.z);
                navHandler.Player.Warp(playerPos);
            }
        }

        private IEnumerator WaitForBlendComplete()
        {
            yield return null;
            yield return new WaitUntil(() => !cmBrain.IsBlending);
            OnBlendComplete();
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
                closestWaypointMap.Add(loc.transform, sortedWaypoints.Values[0]);
                sortedWaypoints.Clear();
            }

            foreach (MountingTask task in mountingTasks)
            {
                if (!task.TaskPreviewCamera) { continue; }
                foreach (Waypoint waypoint in waypoints)
                {
                    Vector3 previewCamPosition = task.TaskPreviewCamera.transform.position;
                    float distance = Vector3.Distance(waypoint.transform.position, previewCamPosition);
                    sortedWaypoints.Add(distance, waypoint);
                }
                closestWaypointMap.Add(task.TaskPreviewCamera.transform, sortedWaypoints.Values[0]);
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
            if (isZoomAdjusting) { yield break; }

            isZoomAdjusting = true;
            float elapsedTime = 0f;
            float startZoom = recomposer.m_ZoomScale;
            float endZoom = newZoomScale;

            while (!Mathf.Approximately(recomposer.m_ZoomScale, endZoom))
            {
                elapsedTime += Time.deltaTime;
                float percentageCompleted = elapsedTime / duration;
                recomposer.m_ZoomScale = Mathf.Lerp(startZoom, endZoom, percentageCompleted);
                yield return null;
            }
            isZoomAdjusting = false;
        }

    }
}
