using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Random = System.Random;

namespace VARLab.TradesElectrical
{
    public class TaskHandler : MonoBehaviour
    {
        public Task CurrentTask
        {
            get => currentTask;
            private set
            {
                currentTask = value;
                currentTaskUpdated?.Invoke(currentTask);
            }
        }

        // Even though MountingTask also has a reference to the mounted Mountable, this
        // dictionary is defined for faster access to mounting tasks via Mountable references
        public Dictionary<Mountable, MountingTask> MountedObjectMap { get; } = new();
        public bool IsGCFeedbackInvoked { private get; set; }

        [SerializeField] private GameObject locationMarker;
        [SerializeField] private TaskSelectionMenuController taskSelectionUI;
        [Header("Events")]
        [SerializeField] private UnityEvent<Task> showEquipmentSelectionMenu = new();
        [SerializeField] private UnityEvent<Task> taskStarted = new();
        [SerializeField] private UnityEvent<Task> taskCompleted = new();
        [SerializeField] private UnityEvent<MountableType> mountableUpdated = new();
        [SerializeField] private UnityEvent<MountingTask, MountableType> swapMountable = new();
        [SerializeField] private UnityEvent<MountingTask> previewingMountLocations = new();
        [SerializeField] private UnityEvent<Task, bool, bool> displaySelectionFeedback = new();
        [SerializeField] private UnityEvent<Task> currentTaskUpdated = new();
        [SerializeField] private UnityEvent allMountingTasksCompleted = new();
        [SerializeField] private UnityEvent<Task> updateUI = new();

        private Task currentTask = Task.None;
        private readonly Dictionary<Task, MountingTask> mountingTaskMap = new();
        private readonly HashSet<Task> completedMountingTasks = new();
        private bool isEditingInProgress = false;
        private readonly HashSet<MountLocation> hiddenLocationSet = new();
        private const int TotalMountingTasks = 4;
        
        private void Awake()
        {
            MountingTask[] tasks =
                FindObjectsByType<MountingTask>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (MountingTask task in tasks)
            {
                mountingTaskMap.Add(task.UserTask, task);
            }
        }

        /// <summary>
        /// Invoked by Task Handler -> Canvas -> Button Container Left button's OnClick events/>
        /// </summary>
        public void OnMountingTaskClick(Task task)
        {
            CurrentTask = task;
            if (completedMountingTasks.Contains(CurrentTask))
            {
                Debug.Log($"Task: {CurrentTask} already completed. Only editing is allowed.");
                return;
            }
            taskStarted?.Invoke(CurrentTask);
        }

        /// <summary>
        /// Invoked by <see cref="ItemSelectionMenuController.ItemSelected"/>
        /// </summary>
        public void OnMountableSelected(MountableType selectedMountableType)
        {
            MountingTask mountingTask = mountingTaskMap[CurrentTask];

            if (isEditingInProgress)
            {
                swapMountable?.Invoke(mountingTask, selectedMountableType);
                return;
            }

            mountableUpdated?.Invoke(selectedMountableType);
            PreviewMountLocations(selectedMountableType);
        }

        /// <summary>
        /// Invoked by <see cref="ItemSelectionMenuController.menuClosed"/>
        /// </summary>
        public void OnIncompleteEquipmentSelection()
        {
            CurrentTask = Task.None;
            isEditingInProgress = false;
        }

        /// <summary>
        /// Invoked by <see cref="EquipmentMounter.mountingFinalized"/>
        /// </summary>
        /// <param name="location">Mounted location</param>
        public void OnEquipmentMounted(MountLocation location)
        {
            if (CurrentTask == Task.None)
            {
                Debug.LogError("Trying to mount an item without a task!");
                return;
            }

            MountingTask mountingTask = mountingTaskMap[CurrentTask];
            mountingTask.SelectedLocation = location;
            mountingTask.SelectedMountable = location.MountedItem;

            completedMountingTasks.Add(CurrentTask);
            MountedObjectMap[location.MountedItem] = mountingTask;

            taskSelectionUI.UpdateMountingCompleteTasksNum(completedMountingTasks.Count);

            taskCompleted?.Invoke(CurrentTask);
            CurrentTask = Task.None;
            isEditingInProgress = false;

            // Verify if all mounting tasks have been completed
            if (HasAllMountingTasksCompleted())
            {
                allMountingTasksCompleted?.Invoke();
            }
        }

        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.redoButtonPressed"/>
        /// </summary>
        public void OnMountRedo()
        {
            PreviewMountLocations();
        }

        public void OnMountableMove(MountingTask task)
        {
            isEditingInProgress = true;
            mountableUpdated?.Invoke(task.SelectedMountable.Type);

            CurrentTask = task.UserTask;

            if (IsGCFeedbackInvoked)
            {
                HideRandomLocationOption(task);
            }

            task.SelectedLocation = null;
            Destroy(task.SelectedMountable.transform.parent.gameObject);

            PreviewMountLocations(task.SelectedMountable.Type);
        }

        public void OnMountableReplace(MountingTask task)
        {
            isEditingInProgress = true;
            CurrentTask = task.UserTask;
            showEquipmentSelectionMenu?.Invoke(CurrentTask);
        }

        /// <summary>
        /// Add a random location to the hide set EXCEPT the one already selected
        /// and the correct location.
        /// </summary>
        /// <param name="mountingTask">Current mounting task</param>
        private void HideRandomLocationOption(MountingTask mountingTask)
        {
            List<MountLocation> hideableLocations = new();

            foreach (MountLocation location in mountingTask.LocationOptions)
            {
                if (mountingTask.CorrectLocation == location) { continue; }
                if (hiddenLocationSet.Contains(location)) { continue; }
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

        private void PreviewMountLocations(MountableType mountableType = MountableType.None)
        {
            MountingTask mountingTask = mountingTaskMap[CurrentTask];
            foreach (MountLocation mountLoc in mountingTask.LocationOptions)
            {
                // Do not show the currently mounted location (before GC feedback)
                if (mountLoc.MountedItem) { continue; }

                // Do not show locations marked to hide (after GC feedback)
                if (hiddenLocationSet.Contains(mountLoc)) { continue; }

                mountLoc.Enable(true);
                if (mountableType != MountableType.None && !mountLoc.MarkerObj)
                {
                    mountLoc.SpawnOptionMarker(locationMarker, mountableType);
                }
            }
            previewingMountLocations?.Invoke(mountingTask);
        }

        /// <summary>
        /// Checks if all mounting tasks have been completed
        /// </summary>
        /// <returns>True if the count of completed tasks equals the total number of tasks, false otherwise.</returns>
        private bool HasAllMountingTasksCompleted()
        {
            return completedMountingTasks.Count == mountingTaskMap.Count;
        }

        public void LimitBoxOptions()
        {
            foreach (var kvp in mountingTaskMap)
            {
                MountingTask mountingTask = kvp.Value;
                bool isCorrectMountable = mountingTask.SelectedMountable.Type == mountingTask.CorrectMountableType;
                if (!isCorrectMountable)
                {
                    updateUI?.Invoke(mountingTask.UserTask);
                }
            }
        }
        
        public void CompleteAndDisplayFeedback()
        {
            int tasksCorrect = 0;
            foreach (var kvp in mountingTaskMap)
            {
                MountingTask mountingTask = kvp.Value;
                bool isCorrectLocation = mountingTask.SelectedLocation == mountingTask.CorrectLocation;
                bool isCorrectMountable = mountingTask.SelectedMountable.Type == mountingTask.CorrectMountableType;
                displaySelectionFeedback?.Invoke(kvp.Key, isCorrectMountable, isCorrectLocation);
                if (isCorrectLocation && isCorrectMountable)
                {
                    tasksCorrect += 1;
                }
            }
            
            if (tasksCorrect == TotalMountingTasks)
            {
                SetupCableTask();
            }
            else
            {
                taskSelectionUI.UpdateMountingCompleteTasksNum(completedMountingTasks.Count);
            }
        }
        
        private void SetupCableTask()
        {
            taskSelectionUI.SetSelectAndMountBtnEnabled(false);
            taskSelectionUI.UpdateMountingCompleteTasksNum(TotalMountingTasks);
            taskSelectionUI.UpdateMountingTaskBtnStatus(TaskListStatus.Complete);
            taskSelectionUI.UpdateSupplyTaskBtnStatus(TaskListStatus.InProgress);
            taskSelectionUI.SetSupplyCableBtnEnabled(true);
        }
    }
}
