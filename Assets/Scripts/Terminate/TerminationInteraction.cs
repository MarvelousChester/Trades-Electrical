using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace VARLab.TradesElectrical
{
    public class TerminationInteraction : MonoBehaviour
    {
        private const int LeftMouseButtonInt = 0;

        //[SerializeField] private TerminateCableTaskHandler taskHandler;
        [SerializeField] private TerminateCableTaskHandler taskHandler;

        private WireSubTask currentSelectedWire;

        [field: SerializeField] public UnityEvent<WireSubTask> PreviewTerminateOptions { get; private set; } = new();

        [field: SerializeField] public UnityEvent<TerminateCableLocation> OrbSelected { get; private set; } = new();

        // This flag is used to avoid unintentional mouse clicks on location markers when panning
        private Transform currentLocationMarker = null;

        void Update()
        {
            bool clickTakenOnUI = EventSystem.current.currentSelectedGameObject != null;
            if (Input.GetMouseButtonDown(LeftMouseButtonInt))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    hit.transform.parent.TryGetComponent(out WireSubTask _) &&
                    !clickTakenOnUI)
                {
                    currentLocationMarker = hit.transform;
                }
            }
            else if (Input.GetMouseButtonUp(LeftMouseButtonInt))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    hit.transform.TryGetComponent(out WireSubTask wire) &&
                    wire.Status == TerminateTaskStatus.FirstTime &&
                    taskHandler.IsDoingSubTask == false &&
                    !clickTakenOnUI)
                {
                    currentSelectedWire = wire;
                    // TODO These 2 lines below not needed
                    var sphere = wire.gameObject.GetComponent<Renderer>();
                    sphere.material.SetColor("_Color", Color.green);

                    //TODO Highlight Cable

                    // Trigger Event, Show Orbs
                    Debug.Log("Object Selected");
                    PreviewTerminateOptions?.Invoke(wire);
                }
                else if (Physics.Raycast(ray, out RaycastHit hit1) &&
                         hit1.transform.TryGetComponent(out TerminateCableLocation location) &&
                         !clickTakenOnUI)
                {
                    Debug.Log("Orb Selected");
                    OrbSelected?.Invoke(location);
                }

            }

        }
    }
}