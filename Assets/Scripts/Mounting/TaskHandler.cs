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
        [SerializeField] private ItemSelectionMenuController itemSelectionUI;
        [Header("Events")]
        [SerializeField] private UnityEvent<Task> showEquipmentSelectionMenu = new();
        [SerializeField] private UnityEvent<Task> taskStarted = new();
        [SerializeField] private UnityEvent<Task> taskCompleted = new();
        [SerializeField] private UnityEvent<MountableName> mountableUpdated = new();
        [SerializeField] private UnityEvent<BoxMountingTask, MountableName> swapMountable = new();
        [SerializeField] private UnityEvent<BoxMountingTask> previewingMountLocations = new();
        [SerializeField] private UnityEvent<CableMountingTask> previewingCableSelection = new();
        [SerializeField] private UnityEvent<Task, bool, bool> displaySelectionFeedback = new();
        [SerializeField] private UnityEvent<Task> currentTaskUpdated = new();
        [SerializeField] private UnityEvent allBoxMountingTasksCompleted = new();
        [SerializeField] private UnityEvent<Task> updateUI = new();
        [SerializeField] private UnityEvent<Task> updateNewDefaultTab = new();
        
        private Task currentTask = Task.None;
        private readonly Dictionary<Task, BoxMountingTask> boxMountingTaskMap = new();
        private readonly Dictionary<Task, CableMountingTask> cableMountingTaskMap = new();
        private readonly HashSet<Task> completedMountingTasks = new();
        private bool isEditingInProgress = false;
        private readonly HashSet<MountLocation> hiddenLocationSet = new();
        private const int TotalMountingTasks = 4;
        
        private void Awake()
        {
            BoxMountingTask[] boxMountingTasks =
                FindObjectsByType<BoxMountingTask>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (BoxMountingTask task in boxMountingTasks)
            {
                boxMountingTaskMap.Add(task.TaskName, task);
            }
            
            CableMountingTask[] cableMountingTasks =
                FindObjectsByType<CableMountingTask>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (CableMountingTask task in cableMountingTasks)
            {
                cableMountingTaskMap.Add(task.TaskName, task);
            }
        }

        // TODO: This added for debugging purposes only. Delete this when connecting cable
        // connection UIs to the system
        private void Update()
        {
            if (Input.GetKeyUp(KeyCode.Q))
            {
                OnMountingTaskClick(Task.ConnectFanBoxToGangBox);
                OnMountableSelected(MountableName.FanToGangA);
            }
            else if (Input.GetKeyUp(KeyCode.W))
            {
                OnMountingTaskClick(Task.ConnectFanBoxToGangBox);
                OnMountableSelected(MountableName.FanToGangB);
            }
            else if (Input.GetKeyUp(KeyCode.E))
            {
                OnMountingTaskClick(Task.ConnectFanBoxToGangBox);
                OnMountableSelected(MountableName.FanToGangC);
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
        public void OnMountableSelected(MountableName selectedMountable)
        {
            if (boxMountingTaskMap.TryGetValue(CurrentTask, out BoxMountingTask boxMountingTask))
            {
                if (isEditingInProgress)
                {
                    swapMountable?.Invoke(boxMountingTask, selectedMountable);
                    return;
                }

                mountableUpdated?.Invoke(selectedMountable);
                PreviewMountLocations(selectedMountable);
            }
            else if (cableMountingTaskMap.TryGetValue(CurrentTask, out CableMountingTask cableMountingTask))
            {
                // Sticking to the iterative method to find the mountable instead of using a data container like
                // a HashSet because the max number of cable selection options is going to be 3.
                foreach (Mountable mountable in cableMountingTask.MountableOptions)
                {
                    if (mountable.Name == selectedMountable)
                    {
                        mountable.gameObject.SetActive(true);
                        previewingCableSelection?.Invoke(cableMountingTask);
                        return;
                    }
                }
            }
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
        /// Invoked by <see cref="BoxMounter.mountingFinalized"/>
        /// </summary>
        /// <param name="location">Mounted location</param>
        public void OnEquipmentMounted(MountLocation location)
        {
            if (CurrentTask == Task.None)
            {
                Debug.LogError("Trying to mount an item without a task!");
                return;
            }

            BoxMountingTask mountingTask = boxMountingTaskMap[CurrentTask];
            mountingTask.SelectedLocation = location;
            mountingTask.SelectedMountable = location.MountedItem;

            completedMountingTasks.Add(CurrentTask);
            MountedObjectMap[location.MountedItem] = mountingTask;
            
            Task newDefaultUITaskTab = DetermineWhichTask(currentTask);
            updateNewDefaultTab?.Invoke(newDefaultUITaskTab);
            taskSelectionUI.UpdateMountingCompleteTasksNum(completedMountingTasks.Count);

            taskCompleted?.Invoke(CurrentTask);
            CurrentTask = Task.None;
            isEditingInProgress = false;

            // Verify if all mounting tasks have been completed
            if (HasAllBoxMountingTasksCompleted())
            {
                allBoxMountingTasksCompleted?.Invoke();
            }
        }
        
        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.redoButtonPressed"/>
        /// </summary>
        public void OnMountRedo()
        {
            PreviewMountLocations();
        }

        public void OnMountableMove(BoxMountingTask task)
        {
            isEditingInProgress = true;
            mountableUpdated?.Invoke(task.SelectedMountable.Name);

            CurrentTask = task.TaskName;

            if (IsGCFeedbackInvoked)
            {
                HideRandomLocationOption(task);
            }

            task.SelectedLocation = null;
            Destroy(task.SelectedMountable.transform.parent.gameObject);

            PreviewMountLocations(task.SelectedMountable.Name);
        }

        public void OnMountableReplace(BoxMountingTask task)
        {
            isEditingInProgress = true;
            CurrentTask = task.TaskName;
            showEquipmentSelectionMenu?.Invoke(CurrentTask);
        }

        /// <summary>
        /// Add a random location to the hide set EXCEPT the one already selected
        /// and the correct location.
        /// </summary>
        /// <param name="mountingTask">Current mounting task</param>
        private void HideRandomLocationOption(BoxMountingTask mountingTask)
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

        private void PreviewMountLocations(MountableName mountableName = MountableName.None)
        {
            BoxMountingTask mountingTask = boxMountingTaskMap[CurrentTask];
            foreach (MountLocation mountLoc in mountingTask.LocationOptions)
            {
                // Do not show the currently mounted location (before GC feedback)
                if (mountLoc.MountedItem) { continue; }

                // Do not show locations marked to hide (after GC feedback)
                if (hiddenLocationSet.Contains(mountLoc)) { continue; }

                mountLoc.Enable(true);
                if (mountableName != MountableName.None && !mountLoc.MarkerObj)
                {
                    mountLoc.SpawnOptionMarker(locationMarker, mountableName);
                }
            }
            previewingMountLocations?.Invoke(mountingTask);
        }

        /// <summary>
        /// Checks if all box mounting tasks have been completed
        /// </summary>
        /// <returns>True if the count of completed tasks equals the total number of tasks, false otherwise.</returns>
        private bool HasAllBoxMountingTasksCompleted()
        {
            return completedMountingTasks.Count == boxMountingTaskMap.Count;
        }

        public void LimitBoxOptions()
        {
            foreach (var kvp in boxMountingTaskMap)
            {
                BoxMountingTask mountingTask = kvp.Value;
                bool isCorrectMountable = mountingTask.SelectedMountable.Name == mountingTask.CorrectMountable;
                if (!isCorrectMountable)
                {
                    updateUI?.Invoke(mountingTask.TaskName);
                }
            }
        }

        public void CompleteAndDisplayFeedback()
        {
            int tasksCorrect = 0;
            foreach (var kvp in boxMountingTaskMap)
            {
                BoxMountingTask mountingTask = kvp.Value;
                bool isCorrectLocation = mountingTask.SelectedLocation == mountingTask.CorrectLocation;
                bool isCorrectMountable = mountingTask.SelectedMountable.Name == mountingTask.CorrectMountable;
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
        
        private Task DetermineWhichTask(Task TaskToDefault)
        {
            Task defaultScreen = Task.None;
            if (completedMountingTasks.Contains(TaskToDefault))
            {
                defaultScreen = Task.None;
                foreach (Task task in itemSelectionUI.MountableUITabOrderLeftToRightList)
                {
                    if (!completedMountingTasks.Contains(task) && task != Task.None && task != TaskToDefault)
                    {
                        defaultScreen = task;
                        break;
                    }
                }
            }
            return defaultScreen;
        }
    }
}
