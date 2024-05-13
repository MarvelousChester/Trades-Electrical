using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class EquipmentMounter : MonoBehaviour
    {
        [SerializeField] private EquipmentFactory factory;

        [SerializeField, Header("Events")]
        private UnityEvent previewMounting = new();

        [SerializeField]
        private UnityEvent<MountLocation, Mountable> mountingFinalized = new();

        [SerializeField]
        private UnityEvent<MeasurementMarkers, Collider> showMeasurements = new();

        /// <summary>
        /// Set by <see cref="TaskHandler.mountableUpdated"/>
        /// </summary>
        public MountableType Mountable { get; set; } = MountableType.None;
        public MountLocation[] MountLocations { get; private set; }

        private const string LocationMarkerTag = "LocationMarker";

        private GameObject mountedObj = null;
        private MountLocation currentMountLoc = null;
        // This flag is used to avoid unintentional mouse clicks on location markers when panning
        private Transform currentLocationMarker = null;

        private void Awake()
        {
            MountLocations =
                FindObjectsByType<MountLocation>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            HideAllMountLocations(shouldDestroy: true);
        }

        private void Update()
        {
            const int LeftMouseButton = 0;
            if (Input.GetMouseButtonDown(LeftMouseButton))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    hit.transform.CompareTag(LocationMarkerTag))
                {
                    currentLocationMarker = hit.transform;
                }
            }
            else if (Input.GetMouseButtonUp(LeftMouseButton))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    hit.transform.CompareTag(LocationMarkerTag) &&
                    hit.transform == currentLocationMarker)
                {
                    Transform parent = hit.transform.parent;
                    Collider parentCollider = parent.GetComponent<Collider>();
                    Mount(Mountable, parentCollider, parent);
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
            foreach (MountLocation location in MountLocations)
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
            currentMountLoc.MountedItem = Mountable;
            mountingFinalized?.Invoke(currentMountLoc, mountedObj.GetComponentInChildren<Mountable>());
            HideAllMountLocations(shouldDestroy: true);
        }

        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.redoButtonPressed"/>
        /// </summary>
        public void OnMountRedo()
        {
            currentMountLoc.MountedItem = MountableType.None;
            Destroy(mountedObj);
        }

        /// <summary>
        /// Invoked by <see cref="TaskHandler.swapMountable"/>
        /// </summary>
        /// <param name="task">Currently editing task</param>
        /// <param name="newMountableType">Mountable type that will replace the old mountable</param>
        public void SwapMountedObject(MountingTask task, MountableType newMountableType)
        {
            task.SelectedLocation.MountedItem = newMountableType;
            Transform oldMountable = task.SelectedMountable.transform.parent;

            GameObject newObj = factory.Spawn(newMountableType);
            newObj.transform.SetPositionAndRotation(oldMountable.position, oldMountable.rotation);
            newObj.name = $"{newMountableType} - {task.SelectedLocation.name}";
            newObj.SetActive(true);
            Destroy(oldMountable.gameObject);

            mountingFinalized?.Invoke(task.SelectedLocation, newObj.GetComponentInChildren<Mountable>());
        }

        private void Mount(MountableType mountable, Collider locatorCollider, Transform locatorTransform)
        {
            if (!locatorTransform.TryGetComponent(out currentMountLoc) ||
                currentMountLoc.MountedItem != MountableType.None)
            {
                return;
            }

            MountingSide mountingSide = currentMountLoc.OverriddenSides.ContainsKey(mountable) ?
                currentMountLoc.OverriddenSides[mountable] : currentMountLoc.DefaultMountingSide;

            Vector3 colliderHalfSize = locatorCollider.bounds.size / 2;
            Vector3 offsetSide = Vector3.Scale(colliderHalfSize, locatorTransform.right);
            Vector3 offsetFront = Vector3.Scale(colliderHalfSize, locatorTransform.forward);

            if (mountingSide == MountingSide.Left)
            {
                offsetSide = -offsetSide;
            }
            else if (mountingSide == MountingSide.Front)
            {
                offsetSide = Vector3.zero;
            }

            mountedObj = factory.Spawn(mountable);
            mountedObj.name = $"{mountable} - {locatorTransform.name}";
            mountedObj.SetActive(true);
            mountedObj.transform.position = locatorTransform.position + offsetSide + offsetFront;
            mountedObj.transform.forward = locatorTransform.forward;

            if (mountingSide == MountingSide.Left)
            {
                mountedObj.transform.Rotate(0f, 0f, 180f);
            }

            HideAllMountLocations(shouldDestroy: false);
            previewMounting?.Invoke();
            showMeasurements?.Invoke(locatorTransform.GetComponent<MeasurementMarkers>(),
                mountedObj.GetComponentInChildren<Collider>());
            currentLocationMarker = null;
        }
    }
}
