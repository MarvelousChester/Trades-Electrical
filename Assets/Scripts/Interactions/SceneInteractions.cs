using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace VARLab.TradesElectrical
{
    public class SceneInteractions : MonoBehaviour
    {
        [field: SerializeField] public UnityEvent<MountLocation> ClickOnMountLocation { get; private set; } = new();
        [field: SerializeField] public UnityEvent<Mountable> ClickOnMountable { get; private set; } = new();
        [field: SerializeField] public UnityEvent<MountableName> ClickOnWire { get; private set; } = new();

        [field: SerializeField]
        public UnityEvent<TerminationOptionType> ClickOnTerminationOption { get; private set; } = new();

        private const int LeftMouseButton = 0;

        private Camera mainCam;
        // This flag is used to avoid unintentional mouse clicks on location markers when panning
        private Transform currentLocationMarker;
        // This flag is used to avoid unintentional mouse clicks on mounted objects when panning
        private Mountable currentMountable;

        private void Start()
        {
            mainCam = Camera.main;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(LeftMouseButton))
            {
                bool clickTakenOnUI = EventSystem.current.currentSelectedGameObject;
                Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
                if (!Physics.Raycast(ray, out RaycastHit hit)) { return; }
                if (clickTakenOnUI) { return; }

                // Flagging GameObjects captured on mouse button down to make sure that the
                // mouse pointer is still on the same object when mouse button up. This will avoid
                // unintentional clicks when panning.
                if (hit.transform.parent.TryGetComponent(out MountLocation _)) 
                {
                    currentLocationMarker = hit.transform;
                }
                if (hit.transform.TryGetComponent(out Mountable mountable))
                {
                    currentMountable = mountable;
                }
            }
            else if (Input.GetMouseButtonUp(LeftMouseButton))
            {
                bool clickTakenOnUI = EventSystem.current.currentSelectedGameObject;
                if (!clickTakenOnUI)
                {
                    HandleInteraction();
                }

                // Reset flags that used to avoid unintentional mouse clicks
                currentLocationMarker = null;
                currentMountable = null;
            }
        }

        private void HandleInteraction()
        {
            Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit)) { return; }

            if (hit.transform.parent.TryGetComponent(out MountLocation mountLocation) &&
                hit.transform == currentLocationMarker)
            {
                // Clicked on a mount location option (Yellow orb)
                ClickOnMountLocation?.Invoke(mountLocation);
            }
            else if (hit.transform.TryGetComponent(out InteractableWire wire))
            {
                // Clicked on a wire/conductor in the scene
                ClickOnWire?.Invoke(wire.Name);
            }
            else if (hit.transform.TryGetComponent(out Mountable mountable) &&
                     mountable == currentMountable)
            {
                // Clicked on a mountable in the scene
                ClickOnMountable?.Invoke(mountable);
            }
            else if (hit.transform.TryGetComponent(out WireTerminationOption terminationOption))
            {
                // Clicked on a wire termination option in a box (small yellow orb)
                ClickOnTerminationOption?.Invoke(terminationOption.Option);
            }
        }
    }
}
