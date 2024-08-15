    using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace VARLab.TradesElectrical
{
    public class BoxMounter : MonoBehaviour, IMounter
    {
        [SerializeField] private EquipmentFactory factory;

        [SerializeField, Header("Events")] private UnityEvent<MountLocation> previewMounting = new();
        [SerializeField] private UnityEvent<MountLocation> mountingFinalized = new();
        [SerializeField] private UnityEvent<MeasurementMarkers, Collider> showMeasurements = new();

        /// <summary>
        /// Set by <see cref="TaskHandler.MountableUpdated"/>
        /// </summary>
        public MountableName CurrentMountable { private get; set; } = MountableName.None;

        private MountLocation[] mountLocations;
        private GameObject mountedObj = null;
        private MountLocation mountLoc = null;
        // This flag is used to avoid unintentional mouse clicks on location markers when panning
        private Transform currentLocationMarker = null;

        private void Awake()
        {
            mountLocations =
                FindObjectsByType<MountLocation>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            HideAllMountLocations(shouldDestroy: true);
        }
                    
        private void Update()
        {
            bool clickTakenOnUI = EventSystem.current.currentSelectedGameObject;
            const int LeftMouseButton = 0;
            if (Input.GetMouseButtonDown(LeftMouseButton))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    hit.transform.parent.TryGetComponent(out MountLocation _) &&
                    !clickTakenOnUI)
                {
                    currentLocationMarker = hit.transform;
                }
            }
            else if (Input.GetMouseButtonUp(LeftMouseButton))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    hit.transform == currentLocationMarker &&
                    hit.transform.parent.TryGetComponent(out MountLocation mountLocation) &&
                    !clickTakenOnUI)

                {
                    mountLoc = mountLocation;
                    OnMountPreview(CurrentMountable);
                }

                currentLocationMarker = null;
            }
        }

        /// <summary>
        /// Invoked from <see cref="ItemSelectionMenuController.MenuDiscarded"/>
        /// Invoked from <see cref="ItemSelectionMenuController.MenuOpened"/>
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

        public void OnMountPreview(MountableName selectedMountable)
        {
            PreviewMountedObject(CurrentMountable, mountLoc);
        }

        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.InstallConfirmButtonPressed"/>
        /// </summary>
        public void OnMountConfirm()
        {
            mountLoc.MountedItem = mountedObj.GetComponentInChildren<Mountable>();
            mountingFinalized?.Invoke(mountLoc);
            HideAllMountLocations(shouldDestroy: true);
        }

        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.InstallRedoButtonPressed"/>
        /// </summary>
        public void OnMountRedo()
        {
            mountLoc.MountedItem = null;
            Destroy(mountedObj);
        }

        /// <summary>
        /// Invoked by <see cref="TaskHandler.SwapMountable"/>
        /// </summary>
        /// <param name="task">Currently editing task</param>
        /// <param name="newMountable">Mountable type that will replace the old mountable</param>
        public void SwapMountedObject(BoxMountingTask task, MountableName newMountable)
        {
            Transform oldMountable = task.SelectedMountable.transform.parent;
            Destroy(oldMountable.gameObject);
            if (newMountable != MountableName.None)
            {
                GameObject newObj = factory.Spawn(newMountable);
                newObj.transform.SetPositionAndRotation(oldMountable.position, oldMountable.rotation);
                newObj.name = $"{newMountable} - {task.SelectedLocation.name}";
                newObj.SetActive(true);
                
                task.SelectedLocation.MountedItem = newObj.GetComponentInChildren<Mountable>();
                mountingFinalized?.Invoke(task.SelectedLocation);
            }

        }

        private void PreviewMountedObject(MountableName objName, MountLocation  location)
        {
            if (location.MountedItem) { return; }
            PlaceMountable(objName, location);

            HideAllMountLocations(shouldDestroy: false);
            previewMounting?.Invoke(location);
            ShowMeasurementsAfterColliderEnables(location);
            currentLocationMarker = null;
        }
        
        /// <summary>
        ///
        /// Invoked by <see cref="BoxMounter.PreviewMountedObject">
        /// </summary>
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
        }

        /// <summary>
        /// Measurement system is using mounted object's collider bounds to draw measurement lines.
        /// To get bounds, the collider should be active and enabled. However, colliders are not
        /// immediately become active once the host GameObject become active. Therefore, we are
        /// giving a bit of time to enable colliders to show measurements.
        /// </summary>
        private void ShowMeasurementsAfterColliderEnables(MountLocation location)
        {
            StartCoroutine(ShowMeasurementsAfterDelayCoroutine(location));
        }

        private IEnumerator ShowMeasurementsAfterDelayCoroutine(MountLocation location)
        {
            yield return new WaitForSeconds(0.1f);
            showMeasurements?.Invoke(location.Measurements, mountedObj.GetComponentInChildren<Collider>());
        }
        
    #if UNITY_EDITOR
        /// <summary>
        /// Used for debugging purposes to place mountable
        /// Invoked by <see cref="TaskSkipper.placeMountables"/>
        /// </summary>
        /// <param name="objName"></param>
        /// <param name="location"></param>
        public void DebugPlaceMountableWithoutConfirmation(MountableName objName, MountLocation location)
        {
            PlaceMountable(objName, location);
            mountLoc = location;
            mountLoc.MountedItem = mountedObj.GetComponentInChildren<Mountable>();
        }
    #endif   
    }
    
    
}
