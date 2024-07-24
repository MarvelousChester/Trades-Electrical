using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace VARLab.TradesElectrical
{
    public class EditMountedObject : MonoBehaviour
    {
        [field: SerializeField, Header("Events")]
        public UnityEvent<BoxMountingTask> StartEditing { get; private set; } = new();

        public bool IsGCFeedbackInvoked { private get; set; } = false;

        [SerializeField] private TaskHandler taskHandler;
        [field: SerializeField] public UnityEvent<string> UpdateMoveButtonText { get; private set; } = new();
        [field: SerializeField] public UnityEvent<string> UpdateReplaceButtonText { get; private set; } = new();
        [field: SerializeField] public UnityEvent<bool> SetEnabledMoveButton { get; private set; } = new();
        [field: SerializeField] public UnityEvent<bool> SetEnabledReplaceButton { get; private set; } = new();
        [field: SerializeField] public UnityEvent<bool> SetEnabledCancelButton { get; private set; } = new();

        [SerializeField] private UnityEvent hideEditDialog = new();
        [SerializeField] private UnityEvent<MeasurementMarkers, Collider> showMeasurements = new();

        // This flag is used to avoid unintentional mouse clicks on mounted objects when panning
        private Mountable currentMountable;
        private BoxMountingTask currentlyEditingTask = null;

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

                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) &&
                    hit.transform.TryGetComponent(out Mountable mountable) &&
                    mountable == currentMountable &&
                    taskHandler.CurrentTask == Task.None &&
                    !clickTakenOnUI)
                {
                    BoxMountingTask mountingTask = taskHandler.MountedObjectMap[currentMountable] as BoxMountingTask;
                    if (!mountingTask)
                    {
                        Debug.LogError("Invalid mounting type!");
                        return;
                    }

                    showMeasurements?.Invoke(
                        mountingTask.SelectedLocation.Measurements,
                        mountingTask.SelectedMountable.GetComponent<Collider>());
                    currentlyEditingTask = mountingTask;
                    UpdateUI(currentlyEditingTask);
                    StartEditing?.Invoke(currentlyEditingTask);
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
        /// <see cref="EditMountedObjectUI.ReplaceButtonPressed"/>
        /// <see cref="EditMountedObjectUI.CancelButtonPressed"/>
        /// </summary>
        public void HideEditDialog()
        {
            hideEditDialog?.Invoke();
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

        /// <summary>
        /// Invoked by <see cref="EditMountedObjectUI.CancelButtonPressed"/>
        /// </summary>
        public void OnCancelButtonClick()
        {
            if (currentlyEditingTask == null) { return; }
            currentlyEditingTask = null;
        }

        private void UpdateUI(BoxMountingTask task)
        {
            string taskName = UIHelper.ToDescription(task.TaskName);
            UpdateMoveButtonText?.Invoke($"Move {taskName}");
            UpdateReplaceButtonText?.Invoke($"Replace {taskName}");

            if (IsGCFeedbackInvoked)
            {
                bool isCorrectLocation = task.SelectedLocation == task.CorrectLocation;
                SetEnabledMoveButton?.Invoke(!isCorrectLocation);
                bool isCorrectMountable = task.SelectedMountable.Name == task.CorrectMountable;
                SetEnabledReplaceButton?.Invoke(!isCorrectMountable);
            }
            else
            {
                SetEnabledMoveButton?.Invoke(true);
                SetEnabledReplaceButton?.Invoke(true);
                SetEnabledCancelButton?.Invoke(true);
            }
        }
    }
}
