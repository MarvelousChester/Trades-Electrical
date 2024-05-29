using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace VARLab.TradesElectrical
{
    public class EditMountedObject : MonoBehaviour
    {
        [SerializeField] private TaskHandler taskHandler;

        [field: SerializeField, Header("Events")]
        public UnityEvent<MountingTask> StartEditing { get; private set; } = new();

        [SerializeField] private UnityEvent hideEditDialog = new();
        [SerializeField] private UnityEvent<MeasurementMarkers, Collider> showMeasurements = new();

        // This flag is used to avoid unintentional mouse clicks on mounted objects when panning
        private Mountable currentMountable;
        private MountingTask currentlyEditingTask = null;

        private bool isDialogUIOpen = false;

        private void Update()
        {
            bool clickTakenOnUI = EventSystem.current.currentSelectedGameObject != null;
            const int LeftMouseButton = 0;
            if (Input.GetMouseButtonDown(LeftMouseButton))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    hit.transform.TryGetComponent(out Mountable mountable) &&
                    taskHandler.CurrentTask == Task.None &&
                    !clickTakenOnUI)
                {
                    currentMountable = mountable;
                }
            }
            else if (Input.GetMouseButtonUp(LeftMouseButton))
            {
                if (isDialogUIOpen)
                {
                    hideEditDialog?.Invoke();
                }

                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    hit.transform.TryGetComponent(out Mountable mountable) &&
                    mountable == currentMountable &&
                    taskHandler.CurrentTask == Task.None &&
                    !clickTakenOnUI)
                {
                    MountingTask mountingTask = taskHandler.MountedObjectMap[currentMountable];
                    showMeasurements?.Invoke(
                        mountingTask.SelectedLocation.Measurements,
                        mountingTask.SelectedMountable.GetComponent<Collider>());
                    StartEditing?.Invoke(mountingTask);
                    currentlyEditingTask = mountingTask;
                }

                currentMountable = null;
            }
        }

        /// <summary>
        /// Invoked by <see cref="EditMountedObjectUI.DialogOpened"/>
        /// </summary>
        public void OnEditDialogOpen()
        {
            isDialogUIOpen = true;
        }

        /// <summary>
        /// Invoked by <see cref="EditMountedObjectUI.DialogClosed"/>
        /// </summary>
        public void OnEditDialogClose()
        {
            isDialogUIOpen = false;
        }

        /// <summary>
        /// Invoked by <see cref="EditMountedObjectUI.MoveButtonPressed"/>
        /// </summary>
        public void OnMoveButtonClick()
        {
            if (currentlyEditingTask == null) { return; }

            taskHandler.OnMountableMove(currentlyEditingTask);
            currentlyEditingTask = null;
        }

        /// <summary>
        /// Invoked by <see cref="EditMountedObjectUI.ReplaceButtonPressed"/>
        /// </summary>
        public void OnReplaceButtonClick()
        {
            if (currentlyEditingTask == null) { return; }

            taskHandler.OnMountableReplace(currentlyEditingTask);
            currentlyEditingTask = null;
        }
    }
}
