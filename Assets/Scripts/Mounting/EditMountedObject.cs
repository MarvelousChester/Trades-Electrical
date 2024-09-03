using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class EditMountedObject : MonoBehaviour
    {
        [field: SerializeField, Header("Events")]
        public UnityEvent<MountingTask> StartEditing { get; private set; } = new();
        [field: SerializeField] public UnityEvent<MountingTask, bool> UpdateCamera { get; private set; } = new();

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
        private MountingTask currentlyEditingTask;
        private bool isAllBoxMountingTasksCorrect;

        public void OnMountableClick(Mountable clickedMountable)
        {
            if (!taskHandler.MountedObjectMap.TryGetValue(clickedMountable, out MountingTask mountingTask))
            {
                Debug.Log($"Make sure the mountable: {clickedMountable.transform.parent.name} is mounted " +
                          $"before editing");
                return;
            }

            currentlyEditingTask = mountingTask;

            if (mountingTask is BoxMountingTask boxMountingTask)
            {
                if (isAllBoxMountingTasksCorrect)
                {
                    Debug.Log("All box mounting tasks are done. Unable to edit boxes anymore.");
                    return;
                }

                showMeasurements?.Invoke(
                    boxMountingTask.SelectedLocation.Measurements,
                    boxMountingTask.SelectedMountable.GetComponent<Collider>());
                UpdateUI(boxMountingTask);
                UpdateCamera?.Invoke(currentlyEditingTask, true);
            }
            else if (mountingTask is CableMountingTask cableMountingTask)
            {
                // TODO: Update camera when editing cables
                UpdateUIForCable();
            }

            StartEditing?.Invoke(currentlyEditingTask);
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

            taskHandler.OnMountableMove((BoxMountingTask)currentlyEditingTask);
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
            currentlyEditingTask = null;
        }

        public void OnAllBoxMountingTasksCorrect()
        {
            isAllBoxMountingTasksCorrect = true;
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

        private void UpdateUIForCable()
        {
            UpdateMoveButtonText?.Invoke($"Move Cable");
            UpdateReplaceButtonText?.Invoke("Replace Cable");

            SetEnabledMoveButton?.Invoke(false);
            SetEnabledReplaceButton?.Invoke(true);
            SetEnabledCancelButton?.Invoke(true);
        }
    }
}
