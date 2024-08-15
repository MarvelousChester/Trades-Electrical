using System.Collections.Generic;
using ArchUnitNET.Domain.Extensions;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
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
                CurrentTaskUpdated?.Invoke(currentTask);
            }
        }

        // Even though MountingTask also has a reference to the mounted Mountable, this
        // dictionary is defined for faster access to mounting tasks via Mountable references
        public Dictionary<Mountable, MountingTask> MountedObjectMap { get; } = new();
        public bool IsGCFeedbackInvoked { private get; set; }

        [SerializeField] private GameObject locationMarker;
        [SerializeField] private TaskSelectionMenuController taskSelectionUI;
        [SerializeField] private ItemSelectionMenuController itemSelectionUI;
        [SerializeField] private SupplyCableSelectionMenuController supplyCableSelectionUI;

        [field: Header("Events")]

        [field: FormerlySerializedAs("showEquipmentSelectionMenu")][field: SerializeField] 
        public UnityEvent<Task> ShowEquipmentSelectionMenu { get; private set; } = new();

        [field: FormerlySerializedAs("showSupplyCableSelectionMenu")][field: SerializeField]
        public UnityEvent<Task> ShowSupplyCableSelectionMenu { get; private set; } = new();

        [field: FormerlySerializedAs("cableMountingTaskSelected")][field: SerializeField]
        public UnityEvent<CableMountingTask> CableMountingTaskSelected { get; private set; } = new();

        [field: FormerlySerializedAs("previewCable")][field: SerializeField]
        public UnityEvent<MountableName> PreviewCable { get; private set; } = new();

        [field: FormerlySerializedAs("taskCompleted")][field: SerializeField]
        public UnityEvent<Task> TaskCompleted { get; private set; } = new();

        [field: FormerlySerializedAs("mountableUpdated")][field: SerializeField]
        public UnityEvent<MountableName> MountableUpdated { get; private set; } = new();

        [field: FormerlySerializedAs("swapMountable")][field: SerializeField]
        public UnityEvent<BoxMountingTask, MountableName> SwapMountable { get; private set; } = new();

        [field: FormerlySerializedAs("swapCable")][field: SerializeField]
        public UnityEvent<MountableName> SwapCable { get; private set; } = new();

        [field: FormerlySerializedAs("previewingMountLocations")][field: SerializeField]
        public UnityEvent<BoxMountingTask> PreviewingMountLocations { get; private set; } = new();

        [field: FormerlySerializedAs("displaySelectionFeedback")][field: SerializeField]
        public UnityEvent<Task, bool, bool> DisplaySelectionFeedback { get; private set; } = new();

        [field: FormerlySerializedAs("currentTaskUpdated")][field: SerializeField]
        public UnityEvent<Task> CurrentTaskUpdated { get; private set; } = new();

        [field: FormerlySerializedAs("allBoxMountingTasksCompleted")][field: SerializeField]
        public UnityEvent AllBoxMountingTasksCompleted { get; private set; } = new();

        [field: FormerlySerializedAs("allSupplyCableTasksCompleted")][field: SerializeField]
        public UnityEvent AllSupplyCableTasksCompleted { get; private set; } = new();

        [field: FormerlySerializedAs("updateUI")][field: SerializeField]
        public UnityEvent<Task> UpdateUI { get; private set; } = new();

        [field: FormerlySerializedAs("updateNewDefaultItemSelectionTab")][field: SerializeField]
        public UnityEvent<Task> UpdateNewDefaultItemSelectionTab { get; private set; } = new();

        [field: FormerlySerializedAs("updateNewDefaultCableSelectionTab")][field: SerializeField]
        public UnityEvent<Task> UpdateNewDefaultCableSelectionTab { get; private set; } = new();

        [field: FormerlySerializedAs("closeToastMessage")][field: SerializeField]
        public UnityEvent<ToastMessageType> CloseToastMessage { get; private set; } = new();

        [field: FormerlySerializedAs("openToastMessage")][field: SerializeField]
        public UnityEvent<ToastMessageType> OpenToastMessage { get; private set; } = new();

        [field: FormerlySerializedAs("confirmInfoChanged")][field: SerializeField]
        public UnityEvent<ConfirmSelectionInfo> ConfirmInfoChanged { get; private set; } = new();

        [field: FormerlySerializedAs("boxMountingWorkflowCompleted")][field: SerializeField]
        public UnityEvent BoxMountingWorkflowCompleted { get; private set; } = new();

        [field: SerializeField] public UnityEvent<int> MountedCableCountUpdated { get; private set; } = new();

        private Task currentTask = Task.None;
        private readonly Dictionary<Task, BoxMountingTask> boxMountingTaskMap = new();
        private readonly Dictionary<Task, List<MountableName>> disableableItemOptionsDict = new();
        private readonly Dictionary<Task, CableMountingTask> cableMountingTaskMap = new();
        private Dictionary<MountableName, string> mountableButtonTextMap;
        private readonly HashSet<Task> completedBoxMountingTasks = new();
        private readonly HashSet<Task> completedCableMountingTasks = new();
        private bool isEditingInProgress = false;
        private readonly HashSet<MountLocation> hiddenLocationSet = new();
        private readonly Dictionary<Task, HashSet<MountableName>> disabledTaskOption = new();
        private ToastMessageType currentToastMessageType;
        private const int TotalMountingTasks = 4;
        private int totalSupplyCableTasksCompletedNum = 0;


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

            foreach (var task in boxMountingTaskMap.Keys)
            {
                disabledTaskOption.Add(task, new HashSet<MountableName>());
            }

            FillListWithDisabableMountTaskOptions();
        }

        /// <summary>
        /// Method That handles GC Invokes and updates the status of the mounting task.
        /// Invoked by <see cref="ReminderDialog.ConfirmButtonPressed"/>
        /// </summary>
        public void SupervisorFeedbackHandler()
        {
            foreach (BoxMountingTask mountTask in boxMountingTaskMap.Values)
            {
                bool mountAndLocationCorrect = mountTask.CorrectLocation == mountTask.SelectedLocation &&
                                               mountTask.SelectedMountable.Name == mountTask.CorrectMountable;
                bool mountAndLocationIncorrect = mountTask.SelectedMountable.Name != mountTask.CorrectMountable &&
                                                 mountTask.CorrectLocation != mountTask.SelectedLocation;

                bool mountCorrectAndLocationIncorrect =
                    mountTask.SelectedMountable.Name == mountTask.CorrectMountable &&
                    mountTask.CorrectLocation != mountTask.SelectedLocation;
                bool mountIncorrectAndLocationCorrect =
                    mountTask.SelectedMountable.Name != mountTask.CorrectMountable &&
                    mountTask.CorrectLocation == mountTask.SelectedLocation;

                if (mountAndLocationCorrect)
                {
                    itemSelectionUI.DisableAllTaskOptions(mountTask.TaskName);
                    mountTask.statusOfTask = MountableTaskStatus.Done;
                }
                else if (mountCorrectAndLocationIncorrect)
                {
                    itemSelectionUI.EnableOnlySelectedOption(mountTask.TaskName);
                    mountTask.statusOfTask = MountableTaskStatus.ChangeLocation;
                    HideRandomLocationOption(mountTask);
                }
                else if (mountIncorrectAndLocationCorrect)
                {
                    LimitBoxOptions(mountTask.TaskName, mountTask.SelectedMountable.Name);
                    mountTask.statusOfTask = MountableTaskStatus.ReplaceBoxOnly;
                }
                else if (mountAndLocationIncorrect)
                {
                    mountTask.statusOfTask = MountableTaskStatus.SetBoxAndLocation;
                    LimitBoxOptions(mountTask.TaskName, mountTask.SelectedMountable.Name);
                    HideRandomLocationOption(mountTask);
                }
            }
        }

        /// <summary>
        /// Invoked by Task Handler -> Canvas -> Button Container Left button's OnClick events/>
        /// </summary>
        public void OnMountingTaskClick(Task task)
        {
            CurrentTask = task;
            if (completedBoxMountingTasks.Contains(CurrentTask) || completedCableMountingTasks.Contains(CurrentTask))
            {
                Debug.Log($"Task: {CurrentTask} already completed. Only editing is allowed.");
            }
        }

        /// <summary>
        /// Invoked by <see cref="ItemSelectionMenuController.ItemSelected"/>
        /// Invoked by <see cref="SupplyCableSelectionMenuController.RouteSelected"/>
        /// </summary>
        public void OnMountableSelected(MountableName selectedMountable)
        {
            MountableUpdated?.Invoke(selectedMountable);
            bool notFirstTime = completedBoxMountingTasks.Contains(currentTask);
            if (boxMountingTaskMap.TryGetValue(CurrentTask, out BoxMountingTask boxMountingTask))
            {
                if (isEditingInProgress || boxMountingTask.statusOfTask == MountableTaskStatus.ReplaceBoxOnly)
                {
                    SwapMountable?.Invoke(boxMountingTask, selectedMountable);
                    return;
                }

                if (notFirstTime && boxMountingTask.statusOfTask == MountableTaskStatus.SetBoxAndLocation)
                {
                    SwapMountable?.Invoke(boxMountingTask, MountableName.None);
                }
                else if (boxMountingTask.statusOfTask == MountableTaskStatus.ChangeLocation)
                {
                    SwapMountable?.Invoke(boxMountingTask, MountableName.None);
                }

                PreviewMountLocations(selectedMountable);
            }
            else if (cableMountingTaskMap.TryGetValue(CurrentTask, out CableMountingTask cableMountingTask))
            {
                if (isEditingInProgress)
                {
                    SwapCable?.Invoke(selectedMountable);
                    return;
                }

                CableMountingTaskSelected?.Invoke(cableMountingTask);
                PreviewCable?.Invoke(selectedMountable);
            }
        }

        /// <summary>
        /// Invoked by <see cref="ItemSelectionMenuController.MenuDiscarded"/>
        /// Invoked by <see cref="SupplyCableSelectionMenuController.CloseButtonPressed"/>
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

            completedBoxMountingTasks.Add(CurrentTask);
            MountedObjectMap[location.MountedItem] = mountingTask;

            Task newDefaultUITaskTab = DetermineWhichTask(CurrentTask,
                completedBoxMountingTasks,
                itemSelectionUI.MountableUITabOrderLeftToRightList);
            UpdateNewDefaultItemSelectionTab?.Invoke(newDefaultUITaskTab);
            taskSelectionUI.UpdateMountingCompleteTasksNum(completedBoxMountingTasks.Count);

            TaskCompleted?.Invoke(CurrentTask);
            CurrentTask = Task.None;
            isEditingInProgress = false;

            // Verify if all mounting tasks have been completed
            if (HasAllBoxMountingTasksCompleted())
            {
                AllBoxMountingTasksCompleted?.Invoke();
            }
        }

        /// <summary>
        /// Invoked by <see cref="CableMounter.mountingFinalized"/>
        /// </summary>
        public void OnCableMounted()
        {
            if (CurrentTask == Task.None)
            {
                Debug.LogError("Trying to mount a cable without a task!");
                return;
            }

            CableMountingTask cableTask = cableMountingTaskMap[CurrentTask];

            completedCableMountingTasks.Add(CurrentTask);
            MountedObjectMap[cableTask.SelectedMountable] = cableTask;

            Task newDefaultUITaskTab = DetermineWhichTask(CurrentTask,
                completedCableMountingTasks,
                supplyCableSelectionUI.MountableUITabOrderLeftToRightList);
            UpdateNewDefaultCableSelectionTab?.Invoke(newDefaultUITaskTab);

            TaskCompleted?.Invoke(CurrentTask);
            CurrentTask = Task.None;
            isEditingInProgress = false;

            MountedCableCountUpdated?.Invoke(completedCableMountingTasks.Count);
            totalSupplyCableTasksCompletedNum = completedCableMountingTasks.Count;
            taskSelectionUI.UpdateSupplyCableCompletedTasksNum(totalSupplyCableTasksCompletedNum);

            if (HasAllSupplyCableTasksCompleted())
            {
                AllSupplyCableTasksCompleted?.Invoke();
            }
        }

        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.InstallRedoButtonPressed"/>
        /// </summary>
        public void OnMountRedo()
        {
            PreviewMountLocations();
        }

        public void OnMountableMove(BoxMountingTask task)
        {
            isEditingInProgress = true;
            MountableUpdated?.Invoke(task.SelectedMountable.Name);

            // Given that the learner is able to move a Mounted Box through the Scene,
            // we need to keep the information in the ConfirmSelectionMenu synced
            string friendlyMountableName = mountableButtonTextMap[task.SelectedMountable.Name];
            ConfirmSelectionInfo cfi =
                ItemSelectionMenuController.GetConfirmSelectionInfo(friendlyMountableName, task.TaskName);
            ConfirmInfoChanged?.Invoke(cfi);

            CurrentTask = task.TaskName;
            task.SelectedLocation = null;
            Destroy(task.SelectedMountable.transform.parent.gameObject);

            PreviewMountLocations(task.SelectedMountable.Name);
        }

        public void OnMountableReplace(BoxMountingTask task)
        {
            isEditingInProgress = true;
            CurrentTask = task.TaskName;
            ShowEquipmentSelectionMenu?.Invoke(CurrentTask);
        }

        /// <summary>
        /// Invoked by <see cref="EditMountedCableObject.StartEditing"/>
        /// </summary>
        /// <param name="task">the current cable mounting task</param>
        public void OnCableReplace(CableMountingTask task)
        {
            isEditingInProgress = true;
            CurrentTask = task.TaskName;
            CableMountingTaskSelected?.Invoke(task);
            ShowSupplyCableSelectionMenu?.Invoke(CurrentTask);
        }

        private void LimitBoxOptions(Task task, MountableName currentSelected)
        {
            bool mountableChanged = !disabledTaskOption[task].Contains(currentSelected);

            if (mountableChanged || disabledTaskOption[task].IsNullOrEmpty())
            {
                DisableCurrentSelectedTaskOption(task, currentSelected);
                int maxDisabableNum = disableableItemOptionsDict[task].Count;
                if (maxDisabableNum == 0)
                {
                    return;
                }

                int randomNumber = new Random().Next(0, maxDisabableNum);
                MountableName randomMountToDisable = disableableItemOptionsDict[task][randomNumber];
                DisableTaskOption(task, randomMountToDisable);
            }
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
                if (mountingTask.CorrectLocation == location)
                {
                    continue;
                }

                if (hiddenLocationSet.Contains(location))
                {
                    continue;
                }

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
                // Do not show locations marked to hide (after GC feedback)
                if (hiddenLocationSet.Contains(mountLoc))
                {
                    continue;
                }

                mountLoc.Enable(true);
                if (mountableName != MountableName.None && !mountLoc.MarkerObj)
                {
                    mountLoc.SpawnOptionMarker(locationMarker, mountableName);
                }
            }

            PreviewingMountLocations?.Invoke(mountingTask);
            currentToastMessageType = ToastMessageType.Info;
            OpenToastMessage?.Invoke(currentToastMessageType);
        }

        /// <summary>
        /// Checks if all box mounting tasks have been completed
        /// </summary>
        /// <returns>True if the count of completed tasks equals the total number of tasks, false otherwise.</returns>
        private bool HasAllBoxMountingTasksCompleted()
        {
            return completedBoxMountingTasks.Count == boxMountingTaskMap.Count;
        }

        private bool HasAllSupplyCableTasksCompleted()
        {
            return completedCableMountingTasks.Count == cableMountingTaskMap.Count;
        }
        
        private void FillListWithDisabableMountTaskOptions()
        {
            foreach (BoxMountingTask mountTask in boxMountingTaskMap.Values)
            {
                List<MountableName> taskDisablableOptions = new();
                foreach (var mountOption in mountTask.MountableOptions)
                {
                    taskDisablableOptions.Add(mountOption);
                }

                taskDisablableOptions.Remove(mountTask.CorrectMountable);
                disableableItemOptionsDict.Add(mountTask.TaskName, taskDisablableOptions);
            }
        }

        private void DisableCurrentSelectedTaskOption(Task task, MountableName currentSelected)
        {
            disableableItemOptionsDict[task].Remove(currentSelected);
            itemSelectionUI.DisableSelectedOption(task);
            disabledTaskOption[task].Add(currentSelected);
        }

        private void DisableTaskOption(Task task, MountableName mountableName)
        {
            disableableItemOptionsDict[task].Remove(mountableName);
            itemSelectionUI.DisableTaskOption(task, mountableName);
            disabledTaskOption[task].Add(mountableName);
        }

        public void CompleteAndDisplayFeedback()
        {
            int tasksCorrect = 0;
            foreach (var kvp in boxMountingTaskMap)
            {
                BoxMountingTask mountingTask = kvp.Value;
                bool isCorrectLocation = mountingTask.SelectedLocation == mountingTask.CorrectLocation;
                bool isCorrectMountable = mountingTask.SelectedMountable.Name == mountingTask.CorrectMountable;
                DisplaySelectionFeedback?.Invoke(kvp.Key, isCorrectMountable, isCorrectLocation);
                if (isCorrectLocation && isCorrectMountable)
                {
                    tasksCorrect += 1;
                }
            }

            if (tasksCorrect == TotalMountingTasks)
            {
                SetupCableTask();
                BoxMountingWorkflowCompleted?.Invoke();
            }
            else
            {
                taskSelectionUI.UpdateMountingCompleteTasksNum(completedBoxMountingTasks.Count);
            }
        }

        public void SetMountableButtonTextMap(Dictionary<MountableName, string> incomingButtonTextMap)
        {
            mountableButtonTextMap = incomingButtonTextMap;
        }

        private void SetupCableTask()
        {
            taskSelectionUI.SetSelectAndMountBtnEnabled(false);
            taskSelectionUI.UpdateMountingCompleteTasksNum(TotalMountingTasks);
            taskSelectionUI.UpdateMountingTaskBtnStatus(TaskListStatus.Complete);
            taskSelectionUI.UpdateSupplyTaskBtnStatus(TaskListStatus.InProgress);
            taskSelectionUI.SetSupplyCableBtnEnabled(true);
        }

        private Task DetermineWhichTask(Task taskToDefault, HashSet<Task> completedTasks,
            List<Task> mountableUITabOrderLeftToRightList)
        {
            Task defaultScreen = Task.None;

            if (completedTasks.Contains(taskToDefault))
            {
                foreach (var task in mountableUITabOrderLeftToRightList)
                {
                    if (!completedTasks.Contains(task) && task != Task.None && task != taskToDefault)
                    {
                        defaultScreen = task;
                        break;
                    }
                }
            }

            return defaultScreen;
        }

        // TODO: This should be in the ToastMessageUI class
        //coroutine for a timed toast message
        //IEnumerator CloseMessageAfterSeconds(int seconds)
        //{
        //    yield return new WaitForSeconds(seconds);
        //    closeToastMessage?.Invoke(currentToastMessageType);
        //}
    }
}