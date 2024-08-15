using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using VARLab.TradesElectrical;

namespace VARLab.TradesElectrical
{
    public class TerminationEditInteraction : MonoBehaviour
    {

        [SerializeField] private TerminateCableTaskHandler taskHandler;
        private WireSubTask currentSelectedWire;
        private WireSubTask currentlyEditingSubTask = null;

        [field: SerializeField] public UnityEvent<WireSubTask> StartEditing { get; private set; } = new();

        // Update is called once per frame
        void Update()
        {
            bool clickTakenOnUI = EventSystem.current.currentSelectedGameObject != null;

            const int LeftMouseButton = 0;
            if (Input.GetMouseButtonDown(LeftMouseButton))
            {
                // Have to make it one only
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    taskHandler.IsDoingSubTask == false &&
                    hit.transform.TryGetComponent(out TerminateWireAnchor anchor) &&
                    anchor.AnchoredWired.Status == TerminateTaskStatus.Editing &&
                    !clickTakenOnUI)
                {
                    currentSelectedWire = anchor.AnchoredWired;
                }
            }
            else if (Input.GetMouseButtonUp(LeftMouseButton))
            {

                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    hit.transform.TryGetComponent(out TerminateWireAnchor anchor) &&
                    taskHandler.IsDoingSubTask == false &&
                    anchor.AnchoredWired == currentSelectedWire &&
                    currentSelectedWire.Status == TerminateTaskStatus.Editing &&
                    !clickTakenOnUI)
                {

                    Debug.Log("Editing Task Started");

                    //UpdateUI(currentlyEditingTask);
                    StartEditing?.Invoke(currentSelectedWire);

                }

                currentSelectedWire = null;
            }
        }
    }
}