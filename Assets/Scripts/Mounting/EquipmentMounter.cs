using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace VARLab.TradesElectrical
{
    public class EquipmentMounter : MonoBehaviour
    {
        [SerializeField] private EquipmentFactory factory;

        [SerializeField, Header("Events")] private UnityEvent<MountLocation> previewMounting = new();
        [SerializeField] private UnityEvent<MountLocation> mountingFinalized = new();
        [SerializeField] private UnityEvent<MeasurementMarkers, Collider> showMeasurements = new();

        /// <summary>
        /// Set by <see cref="TaskHandler.mountableUpdated"/>
        /// </summary>
        public MountableType Mountable { get; set; } = MountableType.None;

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
            bool clickTakenOnUI = EventSystem.current.currentSelectedGameObject != null;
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
                    PreviewMountedObject(Mountable, mountLoc);
                }

                currentLocationMarker = null;
            }
        }

        /// <summary>
        /// Invoked from <see cref="ItemSelectionMenuController.CloseButtonPressed"/>
        /// Invoked from <see cref="ItemSelectionMenuController.MenuOpened"/>
        /// Invoked from <see cref="ConfirmSelectionMenuController.ConfirmButtonPressed"/>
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

        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.confirmButtonPressed"/>
        /// </summary>
        public void OnMountConfirm()
        {
            mountLoc.MountedItem = mountedObj.GetComponentInChildren<Mountable>();
            mountingFinalized?.Invoke(mountLoc);
            HideAllMountLocations(shouldDestroy: true);
        }

        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.redoButtonPressed"/>
        /// </summary>
        public void OnMountRedo()
        {
            mountLoc.MountedItem = null;
            Destroy(mountedObj);
        }

        /// <summary>
        /// Invoked by <see cref="TaskHandler.swapMountable"/>
        /// </summary>
        /// <param name="task">Currently editing task</param>
        /// <param name="newMountableType">Mountable type that will replace the old mountable</param>
        public void SwapMountedObject(MountingTask task, MountableType newMountableType)
        {
            Transform oldMountable = task.SelectedMountable.transform.parent;

            GameObject newObj = factory.Spawn(newMountableType);
            newObj.transform.SetPositionAndRotation(oldMountable.position, oldMountable.rotation);
            newObj.name = $"{newMountableType} - {task.SelectedLocation.name}";
            newObj.SetActive(true);
            Destroy(oldMountable.gameObject);

            task.SelectedLocation.MountedItem = newObj.GetComponentInChildren<Mountable>();
            mountingFinalized?.Invoke(task.SelectedLocation);
        }

        private void PreviewMountedObject(MountableType objType, MountLocation location)
        {
            if (location.MountedItem) { return; }

            Transform locatorTransform = location.transform;
            Vector3 colliderHalfSize = location.LocationCollider.bounds.size / 2;
            Vector3 offsetSide = Vector3.Scale(colliderHalfSize, locatorTransform.right);
            Vector3 offsetFront = Vector3.Scale(colliderHalfSize, locatorTransform.forward);

            MountingSide mountingSide = location.OverriddenSides.ContainsKey(objType) ?
                location.OverriddenSides[objType] : location.DefaultMountingSide;
            if (mountingSide == MountingSide.Left)
            {
                offsetSide = -offsetSide;
            }
            else if (mountingSide == MountingSide.Front)
            {
                offsetSide = Vector3.zero;
            }

            mountedObj = factory.Spawn(objType);
            mountedObj.name = $"{objType} - {locatorTransform.name}";
            mountedObj.SetActive(true);
            mountedObj.transform.position = locatorTransform.position + offsetSide + offsetFront;
            mountedObj.transform.forward = locatorTransform.forward;

            if (mountingSide == MountingSide.Left)
            {
                mountedObj.transform.Rotate(0f, 0f, 180f);
            }

            HideAllMountLocations(shouldDestroy: false);
            previewMounting?.Invoke(location);
            ShowMeasurementsAfterColliderEnables(location);
            currentLocationMarker = null;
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
    }
}
