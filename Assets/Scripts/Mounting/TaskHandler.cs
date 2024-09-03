using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Random = System.Random;

namespace VARLab.TradesElectrical
{
    public class TaskHandler : MonoBehaviour
    {
        // Even though MountingTask also has a reference to the mounted Mountable, this
        // dictionary is defined for faster access to mounting tasks via Mountable references
        public Dictionary<Mountable, MountingTask> MountedObjectMap { get; } = new();
        public bool IsGCFeedbackInvoked { private get; set; }

        [SerializeField] private TaskSelectionMenuController taskSelectionUI;
        [SerializeField] private ItemSelectionMenuController itemSelectionUI;
        [SerializeField] private SupplyCableSelectionMenuController supplyCableSelectionUI;
        [SerializeField] private RunSupplyCableController runSupplyCableUI;

        [SerializeField] private Mounter boxMounter;
        [SerializeField] private Mounter cableMounter;

        [field: Header("Events")]

        [field: FormerlySerializedAs("showEquipmentSelectionMenu")][field: SerializeField] 
        public UnityEvent<Task> ShowEquipmentSelectionMenu { get; private set; } = new();

        [field: FormerlySerializedAs("showSupplyCableSelectionMenu")][field: SerializeField]
        public UnityEvent<Task> ShowSupplyCableSelectionMenu { get; private set; } = new();

        [field: FormerlySerializedAs("displaySelectionFeedback")][field: SerializeField]
        public UnityEvent<Task, bool, bool> DisplaySelectionFeedback { get; private set; } = new();

        [field: FormerlySerializedAs("allBoxMountingTasksCompleted")][field: SerializeField]
        public UnityEvent AllBoxMountingTasksCompleted { get; private set; } = new();

        [field: FormerlySerializedAs("allSupplyCableTasksCompleted")][field: SerializeField]
        public UnityEvent AllSupplyCableTasksCompleted { get; private set; } = new();

        [field: FormerlySerializedAs("updateNewDefaultItemSelectionTab")][field: SerializeField]
        public UnityEvent<Task> UpdateNewDefaultItemSelectionTab { get; private set; } = new();

        [field: FormerlySerializedAs("updateNewDefaultCableSelectionTab")][field: SerializeField]
        public UnityEvent<Task> UpdateNewDefaultCableSelectionTab { get; private set; } = new();

        [field: FormerlySerializedAs("confirmInfoChanged")][field: SerializeField]
        public UnityEvent<ConfirmSelectionInfo> ConfirmInfoChanged { get; private set; } = new();

        [field: SerializeField] public UnityEvent<int> MountedCableCountUpdated { get; private set; } = new();

        private Task currentTask = Task.None;
        private MountingTask currentMountingTask;
        private MountableName selectedMountableType = MountableName.None;
        private readonly Dictionary<Task, BoxMountingTask> boxMountingTaskMap = new();
        private readonly Dictionary<Task, List<MountableName>> disableableItemOptionsDict = new();
        private readonly Dictionary<Task, CableMountingTask> cableMountingTaskMap = new();
        private Dictionary<MountableName, string> mountableButtonTextMap;
        private readonly HashSet<Task> completedBoxMountingTasks = new();
        private readonly HashSet<Task> completedCableMountingTasks = new();
        private readonly Dictionary<Task, HashSet<MountableName>> disabledTaskOption = new();
        private const int TotalMountingTasks = 4;
        // This flag will set when moving/replacing a mountable by clicking on it in the scene
        private bool isEditingViaScene;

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
        /// Invoked when the learner selects a tab of a Task List menu
        /// <see cref="ItemSelectionMenuController.TaskSelected"/>
        /// <see cref="SupplyCableSelectionMenuController.TaskSelected"/>
        /// </summary>
        /// <param name="task">Selected task</param>
        public void OnMountingTaskClick(Task task)
        {
            currentTask = task;

            if (boxMountingTaskMap.TryGetValue(task, out BoxMountingTask boxMountingTask))
            {
                currentMountingTask = boxMountingTask;
            }
            if (cableMountingTaskMap.TryGetValue(task, out CableMountingTask cableMountingTask))
            {
                currentMountingTask = cableMountingTask;
            }

            if (completedBoxMountingTasks.Contains(task) ||
                completedCableMountingTasks.Contains(task))
            {
                Debug.Log($"Task: {currentTask} already completed. Only editing is allowed.");
            }
        }

        /// <summary>
        /// Invoked when a learner selects a mountable from a Task List menu
        /// Invoked by <see cref="ItemSelectionMenuController.ItemSelected"/>
        /// Invoked by <see cref="SupplyCableSelectionMenuController.RouteSelected"/>
        /// </summary>
        /// <param name="selectedMountable">Selected mountable type</param>
        public void OnMountableSelected(MountableName selectedMountable)
        {
            selectedMountableType = selectedMountable;
            currentMountingTask.RequestedMountableName = selectedMountable;

            if (currentMountingTask is BoxMountingTask boxMountingTask)
            {
                bool firstTime = !completedBoxMountingTasks.Contains(currentTask);
                if (firstTime)
                {
                    ((BoxMounter)boxMounter).PreviewMountLocations(boxMountingTask);
                }
                else
                {
                    if (isEditingViaScene || boxMountingTask.Action == MountableAction.Replace)
                    {
                        ReplaceMountable((IReplaceable)boxMounter, boxMountingTask);
                        // Immediately replace the box without showing location options if it is replaced
                        // via the edit dialog (by clicking on the box in the scene)
                        MountingTaskCompleted(boxMountingTask);
                    }
                    else if (boxMountingTask.Action == MountableAction.Move)
                    {
                        MoveMountable((IMovable)boxMounter, boxMountingTask);
                    }
                    else if (boxMountingTask.Action == (MountableAction.Replace | MountableAction.Move))
                    {
                        MoveMountable((IMovable)boxMounter, boxMountingTask);
                    }
                }
            }
            else if (currentMountingTask is CableMountingTask cableMountingTask)
            {
                bool firstTime = !completedCableMountingTasks.Contains(currentTask);
                if (firstTime)
                {
                    cableMountingTask.RequestedMountableName = selectedMountable;
                    MountPreview(cableMounter, cableMountingTask);
                }
                else
                {
                    ReplaceMountable((IReplaceable)cableMounter, cableMountingTask);
                    MountingTaskCompleted(cableMountingTask);
                }
            }
        }

        /// <summary>
        /// Invoked when the learner close a Task List menu without selecting a mountable type
        /// <see cref="ItemSelectionMenuController.MenuDiscarded"/>
        /// <see cref="SupplyCableSelectionMenuController.CloseButtonPressed"/>
        /// </summary>
        public void OnIncompleteEquipmentSelection()
        {
            currentTask = Task.None;
            isEditingViaScene = false;
        }

        /// <summary>
        /// Invoked when a learner clicks on a location option (yellow orb)
        /// </summary>
        /// <param name="clickedLocation">Selected location</param>
        public void OnMountLocationClick(MountLocation clickedLocation)
        {
            BoxMountingTask boxMountingTask = boxMountingTaskMap[currentTask];
            boxMountingTask.SelectedLocation = clickedLocation;
            boxMountingTask.RequestedMountableName = selectedMountableType;
            MountPreview(boxMounter, boxMountingTask);
        }

        /// <summary>
        /// Invoked when the learner clicks on the "Confirm" button of the confirmation dialog
        /// <see cref="ConfirmSelectionMenuController.InstallConfirmButtonPressed"/>
        /// <see cref="ConfirmSelectionMenuController.PreviewConfirmButtonPressed"/>
        /// </summary>
        public void OnMountConfirm()
        {
            if (currentMountingTask is BoxMountingTask)
            {
                boxMounter.OnMountConfirm();
            }
            else if (currentMountingTask is CableMountingTask)
            {
                cableMounter.OnMountConfirm();
            }
            MountingTaskCompleted(currentMountingTask);
        }

        /// <summary>
        /// Invoked when the learner clicks on the "Redo" button of the confirmation dialog
        /// <see cref="ConfirmSelectionMenuController.InstallRedoButtonPressed"/>
        /// <see cref="ConfirmSelectionMenuController.PreviewRedoButtonPressed"/>
        /// </summary>
        public void OnMountRedo()
        {
            if (currentMountingTask is BoxMountingTask)
            {
                boxMounter.OnMountRedo();
                ((BoxMounter)boxMounter).PreviewMountLocations(currentMountingTask);
            }
            else if (currentMountingTask is CableMountingTask)
            {
                cableMounter.OnMountRedo();
            }
        }

        /// <summary>
        /// Move a box by clicking on it via <see cref="EditMountedObject"/>
        /// </summary>
        /// <param name="task">Relevant MountingTask</param>
        public void OnMountableMove(BoxMountingTask task)
        {
            isEditingViaScene = true;
            currentMountingTask = task;
            selectedMountableType = task.SelectedMountable.Name;
            currentTask = task.TaskName;

            // Given that the learner is able to move a Mounted Box through the Scene,
            // we need to keep the information in the ConfirmSelectionMenu synced
            string friendlyMountableName = mountableButtonTextMap[task.SelectedMountable.Name];
            ConfirmSelectionInfo cfi =
                ItemSelectionMenuController.GetConfirmSelectionInfo(friendlyMountableName, task.TaskName);
            ConfirmInfoChanged?.Invoke(cfi);

            // Destroy currently selected Mountable reference from relevant BoxMountingTask
            task.SelectedLocation = null;
            Destroy(task.SelectedMountable.transform.parent.gameObject);

            ((BoxMounter)boxMounter).PreviewMountLocations(task);
        }

        /// <summary>
        /// Replace a mountable by clicking on it via <see cref="EditMountedObject"/>
        /// </summary>
        /// <param name="mountingTask">Relevant MountingTask</param>
        public void OnMountableReplace(MountingTask mountingTask)
        {
            isEditingViaScene = true;
            currentMountingTask = mountingTask;
            currentTask = mountingTask.TaskName;

            if (mountingTask is BoxMountingTask)
            {
                ShowEquipmentSelectionMenu?.Invoke(currentTask); 
            }
            else if (mountingTask is CableMountingTask)
            {
                ShowSupplyCableSelectionMenu?.Invoke(currentTask);
            }
        }

        private void MountPreview(Mounter mounter, MountingTask mountingTask)
        {
            mounter.OnMountPreview(mountingTask);
        }

        private void ReplaceMountable(IReplaceable replaceable, MountingTask mountingTask)
        {
            replaceable.OnMountableReplace(mountingTask);
        }

        private void MoveMountable(IMovable movable, MountingTask mountingTask)
        {
            movable.OnMountableMove(mountingTask);
        }

        private void MountingTaskCompleted(MountingTask task)
        {
            if (task is BoxMountingTask boxMountingTask)
            {
                completedBoxMountingTasks.Add(boxMountingTask.TaskName);

                Task newDefaultUITaskTab = DetermineWhichTask(task.TaskName,
                    completedBoxMountingTasks,
                    itemSelectionUI.MountableUITabOrderLeftToRightList);
                UpdateNewDefaultItemSelectionTab?.Invoke(newDefaultUITaskTab);

                taskSelectionUI.UpdateMountingCompleteTasksNum(completedBoxMountingTasks.Count);

                if (HasAllBoxMountingTasksCompleted())
                {
                    AllBoxMountingTasksCompleted?.Invoke();
                }
            }
            else if (task is CableMountingTask cableMountingTask)
            {
                completedCableMountingTasks.Add(cableMountingTask.TaskName);

                Task newDefaultUITaskTab = DetermineWhichTask(task.TaskName,
                    completedCableMountingTasks,
                    supplyCableSelectionUI.MountableUITabOrderLeftToRightList);
                UpdateNewDefaultCableSelectionTab?.Invoke(newDefaultUITaskTab);

                int completedTaskCount = completedCableMountingTasks.Count;
                taskSelectionUI.UpdateSupplyCableCompletedTasksNum(completedTaskCount);
                runSupplyCableUI.UpdateSupplyToBoxesCompleteTasksNum(completedTaskCount);

                if (HasAllSupplyCableTasksCompleted())
                {
                    AllSupplyCableTasksCompleted?.Invoke();
                }
            }

            MountedObjectMap[task.SelectedMountable] = task;
            isEditingViaScene = false;
            currentTask = Task.None;
            currentMountingTask = null;
        }

        /// <summary>
        /// Limit box options from the Task List menu
        /// </summary>
        /// <param name="task">Relevant task</param>
        /// <param name="currentSelected">Currently selected mountable type</param>
        private void LimitBoxOptions(Task task, MountableName currentSelected)
        {
            bool mountableChanged = !disabledTaskOption[task].Contains(currentSelected);

            if (mountableChanged || disabledTaskOption[task].Count == 0)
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
        /// Checks if all box mounting tasks have been completed
        /// </summary>
        /// <returns>True if the count of completed tasks equals the total number of tasks, false otherwise.</returns>
        private bool HasAllBoxMountingTasksCompleted()
        {
            return completedBoxMountingTasks.Count == boxMountingTaskMap.Count;
        }

        /// <summary>
        /// Checks if all cable mounting tasks have been completed
        /// </summary>
        /// <returns>True if the count of completed tasks equals the total number of tasks, false otherwise.</returns>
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
                    mountTask.Action = MountableAction.None;
                }
                else if (mountCorrectAndLocationIncorrect)
                {
                    itemSelectionUI.EnableOnlySelectedOption(mountTask.TaskName);
                    mountTask.Action = MountableAction.Move;
                    ((BoxMounter)boxMounter).HideRandomLocationOption(mountTask);
                }
                else if (mountIncorrectAndLocationCorrect)
                {
                    LimitBoxOptions(mountTask.TaskName, mountTask.SelectedMountable.Name);
                    mountTask.Action = MountableAction.Replace;
                }
                else if (mountAndLocationIncorrect)
                {
                    mountTask.Action = MountableAction.Move | MountableAction.Replace;
                    LimitBoxOptions(mountTask.TaskName, mountTask.SelectedMountable.Name);
                    ((BoxMounter)boxMounter).HideRandomLocationOption(mountTask);
                }
            }
        }
    }
}