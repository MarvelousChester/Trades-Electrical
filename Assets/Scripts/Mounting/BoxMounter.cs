using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Random = System.Random;

namespace VARLab.TradesElectrical
{
    public class BoxMounter : Mounter, IReplaceable, IMovable, IAutomaticPlaceable
    {
        [SerializeField] private GameObject locationMarker;
        [SerializeField] private EquipmentFactory factory;

        [field: SerializeField]
        public UnityEvent<BoxMountingTask> PreviewingMountLocations { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent<ToastMessageType, string, float> OpenToastMessage { get; private set; } = new();

        [field: SerializeField] 
        public UnityEvent<Mountable> BoxMounted { get; private set; } = new();
        
        [field: SerializeField] 
        public UnityEvent<Mountable> BoxDestroyed { get; private set; } = new();

        [field: SerializeField] public UnityEvent<Transform> LookAtMountedObject = new();
        
        public UnityEvent AskForConfirmation = new();

        private const string LocationSelectionToastPrefix = "Select a location to preview the ";

        [Header("Events")]
        [SerializeField] private UnityEvent<BoxMountingTask> previewMounting = new();
        [SerializeField] private UnityEvent<MountingTask> mountingFinalized = new();
        [SerializeField] private UnityEvent<MountLocation> playMountingAnimation = new();
        [SerializeField] private UnityEvent<MeasurementMarkers, Collider> showMeasurements = new();
        [SerializeField] private UnityEvent hideMeasurements = new();

        private MountLocation[] mountLocations;
        private GameObject mountedObj;
        private MountLocation mountLoc;
        private BoxMountingTask previewingMountingTask;
        private readonly HashSet<MountLocation> hiddenLocationSet = new();

        private void Awake()
        {
            mountLocations =
                FindObjectsByType<MountLocation>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            HideAllMountLocations(shouldDestroy: true);
        }

        public void PreviewMountLocations(MountingTask mountingTask)
        {
            if (mountingTask is not BoxMountingTask boxMountingTask)
            {
                Debug.LogError($"Trying to preview the mount locations for an invalid task");
                return;
            }

            previewingMountingTask = boxMountingTask;
            foreach (MountLocation location in boxMountingTask.LocationOptions)
            {
                // Do not show locations marked to hide (after GC feedback)
                if (hiddenLocationSet.Contains(location))
                {
                    continue;
                }

                location.Enable(true);
                MountableName requestedMountable = boxMountingTask.RequestedMountableName;
                if (boxMountingTask.RequestedMountableName != MountableName.None && !location.MarkerObj)
                {
                    location.SpawnOptionMarker(locationMarker, requestedMountable);
                }
            }

            PreviewingMountLocations?.Invoke(boxMountingTask);
            OpenToastMessage?.Invoke(ToastMessageType.Info,
                LocationSelectionToastPrefix + boxMountingTask.TaskName.ToDescription(), ToastMessageUI.NoTimeout);
        }

        /// <summary>
        /// Invoked from <see cref="BoxMountingSelectionMenuController.Cancelled"/>
        /// Invoked from <see cref="BoxMountingSelectionMenuController.MenuOpened"/>
        /// Invoked from <see cref="ConfirmSelectionMenuController.InstallConfirmButtonPressed"/>
        /// </summary>
        public void HideAllMountLocations(bool shouldDestroy)
        {
            foreach (MountLocation location in mountLocations)
            {
                location.Enable(false);

                if (shouldDestroy)
                {
                    location.DestroyMarker();
                }
            }
        }

        public override void OnMountPreview(MountingTask mountingTask)
        {
            BoxMountingTask boxMountingTask = mountingTask as BoxMountingTask;
            if (!boxMountingTask)
            {
                Debug.LogError("Trying to preview an invalid box");
                return;
            }

            mountLoc = boxMountingTask.SelectedLocation;
            PreviewMountedObject(boxMountingTask);
        }

        public override void OnMountConfirm()
        {
            Mountable mountedItem = mountedObj.GetComponentInChildren<Mountable>();
            mountLoc.MountedItem = mountedItem;
            BoxMounted?.Invoke(mountedItem);
            
            mountingFinalized?.Invoke(previewingMountingTask);
            playMountingAnimation?.Invoke(mountLoc);
            hideMeasurements?.Invoke();
            HideAllMountLocations(shouldDestroy: true);
            previewingMountingTask = null;
        }

        public override void OnMountRedo()
        {
            hideMeasurements?.Invoke();
            HideAllMountLocations(shouldDestroy: false);

            mountLoc.MountedItem = null;
            Destroy(mountedObj);

            PreviewMountLocations(previewingMountingTask);
        }

        public bool OnMountableReplace(MountingTask mountingTask)
        {
            BoxMountingTask task = (BoxMountingTask)mountingTask;
            if (!task)
            {
                Debug.LogError("Trying to swap an invalid box!");
                return false;
            }

            if (mountingTask.RequestedMountableName != MountableName.None)
            {
                AutomaticMountablePlace(task);
                mountingFinalized?.Invoke(task);
                playMountingAnimation?.Invoke(task.SelectedLocation);

                // When editing in the scene, the camera is already looking at the
                // previously mounted object, so there's no need to redirect the camera view.
                if (!IsEditingViaScene)
                {
                    LookAtMountedObject?.Invoke(task.SelectedMountable.gameObject.transform);
                }
            }

            return true;
        }
        
        public void OnMountableMove(MountingTask mountingTask)
        {
            Mountable currentItem = mountingTask.SelectedMountable;
            BoxDestroyed?.Invoke(currentItem);
            Transform currentlyMountedBoxTransform = currentItem.transform.parent;
            Destroy(currentlyMountedBoxTransform.gameObject);
            PreviewMountLocations(mountingTask);
        }

        /// <summary>
        /// Invoked when a learner clicks on a location option (yellow orb)
        /// </summary>
        /// <param name="clickedLocation">Selected location</param>
        public void OnMountLocationClick(MountLocation clickedLocation)
        {
            previewingMountingTask.SelectedLocation = clickedLocation;
            OnMountPreview(previewingMountingTask);
        }

        /// <summary>
        /// Add a random location to the hide set EXCEPT the one already selected
        /// and the correct location.
        /// </summary>
        /// <param name="mountingTask">Current mounting task</param>
        public void HideRandomLocationOption(BoxMountingTask mountingTask)
        {
            List<MountLocation> hideableLocations = new();

            foreach (MountLocation location in mountingTask.LocationOptions)
            {
                if (mountingTask.CorrectLocation == location)
                {
                    continue;
                }

                if (hiddenLocationSet.Contains(location))
                {
                    continue;
                }

                if (mountingTask.SelectedLocation == location)
                {
                    hiddenLocationSet.Add(location);
                    continue;
                }

                hideableLocations.Add(location);
            }

            // Generate a random number from the range of 0 to hideableLocations.Count
            int randomIndex = new Random().Next(hideableLocations.Count);
            if (hideableLocations.Count > 0)
            {
                hiddenLocationSet.Add(hideableLocations[randomIndex]);
            }
        }

        private void PreviewMountedObject(BoxMountingTask boxMountingTask)
        {
            MountLocation location = boxMountingTask.SelectedLocation;
            if (!location.MountedItem) // Previewing for the first time (when mounting)
            {
                PlaceMountable(boxMountingTask.RequestedMountableName, location);
                boxMountingTask.SelectedMountable = mountedObj.GetComponentInChildren<Mountable>();
                HideAllMountLocations(shouldDestroy: false);
                AskForConfirmation?.Invoke();
            }

            previewMounting?.Invoke(boxMountingTask);
            ShowMeasurementsAfterColliderEnables(boxMountingTask);
        }

        private void PlaceMountable(MountableName objName, MountLocation location)
        {
            if (location.MountedItem) { return; }
            Transform locatorTransform = location.transform;
            Vector3 colliderHalfSize = location.LocationCollider.bounds.size / 2;
            Vector3 offsetSide = Vector3.Scale(colliderHalfSize, locatorTransform.right);
            Vector3 offsetFront = Vector3.Scale(colliderHalfSize, locatorTransform.forward);

            MountingSide mountingSide = location.OverriddenSides.ContainsKey(objName) ?
                location.OverriddenSides[objName] : location.DefaultMountingSide;
            if (mountingSide == MountingSide.Left)
            {
                offsetSide = -offsetSide;
            }
            else if (mountingSide == MountingSide.Front)
            {
                offsetSide = Vector3.zero;
            }

            mountedObj = factory.Spawn(objName);
            mountedObj.name = $"{objName} - {locatorTransform.name}";
            mountedObj.SetActive(true);
            mountedObj.transform.position = locatorTransform.position + offsetSide + offsetFront;
            mountedObj.transform.forward = locatorTransform.forward;

            if (mountingSide == MountingSide.Left)
            {
                mountedObj.transform.Rotate(0f, 0f, 180f);
            }

            // Merge meshes if applicable
            foreach (MeshMerger merger in mountedObj.GetComponentsInChildren<MeshMerger>(true))
            {
                merger.MergeMeshes();
            }
        }
        
        private void DestroyMountableInTask(BoxMountingTask mountingTask)
        {
            Mountable oldMountable = mountingTask.SelectedMountable;
            BoxDestroyed?.Invoke(oldMountable);
            
            Transform oldMountableTransform = oldMountable.transform.parent; 
            Destroy(oldMountableTransform.gameObject);
            mountingTask.SelectedLocation.MountedItem = null;
            mountingTask.SelectedMountable = null;
           
        }
        
        /// <summary>
        /// Measurement system is using mounted object's collider bounds to draw measurement lines.
        /// To get bounds, the collider should be active and enabled. However, colliders are not
        /// immediately become active once the host GameObject become active. Therefore, we are
        /// giving a bit of time to enable colliders to show measurements.
        /// </summary>
        private void ShowMeasurementsAfterColliderEnables(BoxMountingTask task)
        {
            StartCoroutine(ShowMeasurementsAfterDelayCoroutine(task));
        }

        private IEnumerator ShowMeasurementsAfterDelayCoroutine(BoxMountingTask task)
        {
            yield return new WaitForSeconds(0.1f);
            showMeasurements?.Invoke(task.SelectedLocation.Measurements,
                                     task.SelectedMountable.GetComponent<Collider>());
        }
        
        /// <summary>
        /// Automatically places mountable without any user input
        /// Invoked by <see cref="TaskSkipper.placeMountables"/>
        /// </summary>
        /// <param name="objName"></param>
        /// <param name="location"></param>
        public void AutomaticMountablePlace(MountingTask mountingTask)
        {
            BoxMountingTask task = (BoxMountingTask)mountingTask;
            if (task.SelectedMountable != null)
            {
                DestroyMountableInTask(task);
            }
            mountLoc = task.SelectedLocation;
            mountLoc.Enable(true);
            mountLoc.SpawnOptionMarker(locationMarker, task.RequestedMountableName);
            PlaceMountable(task.RequestedMountableName, task.SelectedLocation);

            mountLoc.MountedItem = mountedObj.GetComponentInChildren<Mountable>();
            task.SelectedMountable = mountedObj.GetComponentInChildren<Mountable>();
            mountLoc.DestroyMarker();
            BoxMounted?.Invoke(task.SelectedMountable);
        }
        
      
    }
}
