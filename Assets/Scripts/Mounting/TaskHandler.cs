using System.Collections.Generic;
using System.Linq;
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
        public bool IsGCFeedbackInvoked { get; set; }

        [SerializeField] private TaskSelectionMenuController taskSelectionUI;
        [SerializeField] private TabbedTaskMenuController itemSelectionUI;
        [SerializeField] private TabbedTaskMenuController supplyCableSelectionUI;
        [SerializeField] private RunSupplyCableMenuController runSupplyCableUI;
        [SerializeField] private FeedbackHandler feedbackHandler;

        [SerializeField] private BoxMounter boxMounter;
        [SerializeField] private CableMounter cableMounter;
        [SerializeField] private WireMounter wireMounter;
        [SerializeField] private DeviceMounter deviceMounter;

        [field: Header("Events")]

        [field: FormerlySerializedAs("showEquipmentSelectionMenu")][field: SerializeField] 
        public UnityEvent<Task> ShowEquipmentSelectionMenu { get; private set; } = new();

        [field: FormerlySerializedAs("showSupplyCableSelectionMenu")][field: SerializeField]
        public UnityEvent<Task> ShowSupplyCableSelectionMenu { get; private set; } = new();

        [field: FormerlySerializedAs("displaySelectionFeedback")][field: SerializeField]
        public UnityEvent<Task, bool, bool> DisplaySelectionFeedback { get; private set; } = new();
        
        [field: FormerlySerializedAs("updateNewDefaultItemSelectionTab")][field: SerializeField]
        public UnityEvent<Task> UpdateNewDefaultItemSelectionTab { get; private set; } = new();

        [field: FormerlySerializedAs("updateNewDefaultCableSelectionTab")][field: SerializeField]
        public UnityEvent<Task> UpdateNewDefaultCableSelectionTab { get; private set; } = new();

        [field: FormerlySerializedAs("confirmInfoChanged")][field: SerializeField]
        public UnityEvent<ConfirmSelectionInfo> ConfirmInfoChanged { get; private set; } = new();

        [field: SerializeField] public UnityEvent<int> MountedCableCountUpdated { get; private set; } = new();

        [field: SerializeField] public UnityEvent<bool> DisableContractorFeedback { get; private set; } = new();


        //
        [Header("Task Completion Events")]

        [FormerlySerializedAs("AllBoxMountingTasksCompleted")]
        public UnityEvent BoxMountingTasksCompleted = new();

        public UnityEvent BoxMountingTasksCorrect = new();

        [FormerlySerializedAs("AllSupplyCableTasksCompleted")]
        public UnityEvent SupplyCableTasksCompleted = new();

        public UnityEvent SupplyCableTasksCorrect = new();

        [FormerlySerializedAs("WireMountingTasksCompleted")]
        public UnityEvent TerminateCableTasksCompleted = new();

        public UnityEvent TerminateCableTasksCorrect = new();

        // Unused events until "Final" steps are implemented
        public UnityEvent DeviceInstallTasksCompleted = new();

        public UnityEvent DeviceInstallTasksCorrect = new();


        // Private fields
        private MountingTask currentMountingTask;
        private Mounter currentMounter;
        private readonly Dictionary<Task, List<MountableName>> disableableItemOptionsDict = new();
        private readonly Dictionary<Task, MountingTask> allMountingTasksMap = new();
        private Dictionary<MountableName, string> mountableButtonTextMap;
        private readonly HashSet<MountingTask> completedMountingTasks = new();
        private readonly Dictionary<Task, HashSet<MountableName>> disabledTaskOption = new();
        private const int TotalMountingTasks = 4;
        
        private bool boxMountingTaskCorrectlyCompleted = false;
        
        // This flag will set when moving/replacing a mountable by clicking on it in the scene
        private bool isEditingViaScene;
        
        // This flag will be set when a mountable is being mounted for the first time
        private bool isMountingFirstTime;

        public int GetCompletedTasksNum()
        {
            return completedMountingTasks.Count;
        }
        
        private void Awake()
        {
            MountingTask[] mountingTasks =
                FindObjectsByType<MountingTask>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (MountingTask mountingTask in mountingTasks)
            {
                allMountingTasksMap.Add(mountingTask.TaskName, mountingTask);
            }

            foreach (var task in allMountingTasksMap.Keys)
            {
                disabledTaskOption.Add(task, new HashSet<MountableName>());
            }

            FillListWithDisabableMountTaskOptions();
        }

        /// <summary>
        /// Invoked when the learner selects a tab of a Task List menu
        /// <see cref="BoxMountingSelectionMenuController.TaskSelected"/>
        /// <see cref="SupplyCableSelectionMenuController.TaskSelected"/>
        /// </summary>
        /// <param name="task">Selected task</param>
        public void OnMountingTaskClick(Task task)
        {
            if (!allMountingTasksMap.TryGetValue(task, out MountingTask mountingTask))
            {
                Debug.LogError("Selected an invalid task!");
                return;
            }

            if (mountingTask is BoxMountingTask boxMountingTask)
            {
                currentMountingTask = boxMountingTask;
                currentMounter = boxMounter;
            }
            else if (mountingTask is CableMountingTask cableMountingTask)
            {
                currentMountingTask = cableMountingTask;
                currentMounter = cableMounter;
            }
            else if (mountingTask is WireMountingTask wireMountingTask)
            {
                currentMountingTask = wireMountingTask;
                currentMounter = wireMounter;
                wireMounter.PrepareToPreview(wireMountingTask);
            }
            else if (mountingTask is DeviceMountingTask deviceMountingTask)
            {
                currentMountingTask = deviceMountingTask;
                currentMounter = deviceMounter;
            }
        }
        
        /// <summary>
        /// Invoked when a learner selects a mountable from a Task List menu
        /// Invoked by <see cref="BoxMountingSelectionMenuController.ItemSelected"/>
        /// Invoked by <see cref="SupplyCableSelectionMenuController.RouteSelected"/>
        /// </summary>
        /// <param name="selectedMountable">Selected mountable type</param>
        public void OnMountableSelected(MountableName selectedMountable)
        {
            currentMountingTask.RequestedMountableName = selectedMountable;

            currentMounter.IsEditingViaScene = isEditingViaScene;
            isMountingFirstTime = !completedMountingTasks.Contains(currentMountingTask);
            if (currentMountingTask is BoxMountingTask boxMountingTask)
            {
                if (isMountingFirstTime)
                {
                    boxMounter.PreviewMountLocations(boxMountingTask);
                }
                else
                {
                    if (isEditingViaScene || boxMountingTask.Action == MountableAction.Replace)
                    {
                        ReplaceMountable(boxMounter, boxMountingTask);
                        // Immediately replace the box without showing location options if it is replaced
                        // via the edit dialog (by clicking on the box in the scene)
                        MountingTaskCompleted(boxMountingTask);
                    }
                    else if (boxMountingTask.Action == MountableAction.Move)
                    {
                        MoveMountable(boxMounter, boxMountingTask);
                    }
                    else if (boxMountingTask.Action == (MountableAction.Replace | MountableAction.Move))
                    {
                        MoveMountable(boxMounter, boxMountingTask);
                    }
                }
            }
            else if (currentMountingTask is CableMountingTask cableMountingTask)
            {
                if (isMountingFirstTime)
                {
                    cableMountingTask.RequestedMountableName = selectedMountable;
                    MountPreview(cableMounter, cableMountingTask);
                }
                else
                {
                    ReplaceMountable(cableMounter, cableMountingTask);
                    MountingTaskCompleted(cableMountingTask);
                }
            }
            else if (currentMountingTask is WireMountingTask wireMountingTask)
            {
                wireMounter.ShowTerminationOptions(wireMountingTask);
            }
            else if (currentMountingTask is DeviceMountingTask deviceMountingTask)
            {
                deviceMountingTask.InteractingMountableName = selectedMountable;
                deviceMounter.PrepareToPreview(deviceMountingTask);
            }
        }

        /// <summary>
        /// Invoked when the learner close a Task List menu without selecting a mountable type
        /// <see cref="BoxMountingSelectionMenuController.Cancelled"/>
        /// <see cref="SupplyCableSelectionMenuController.CloseButtonPressed"/>
        /// </summary>
        public void OnIncompleteEquipmentSelection()
        {
            isEditingViaScene = false;
        }

        /// <summary>
        /// Invoked when the learner clicks on the "Confirm" button of the confirmation dialog
        /// <see cref="ConfirmSelectionMenuController.InstallConfirmButtonPressed"/>
        /// <see cref="ConfirmSelectionMenuController.PreviewConfirmButtonPressed"/>
        /// </summary>
        public void OnMountConfirm()
        {
            currentMounter.OnMountConfirm();
        }

        /// <summary>
        /// Invoked when the learner clicks on the "Redo" button of the confirmation dialog
        /// <see cref="ConfirmSelectionMenuController.InstallRedoButtonPressed"/>
        /// <see cref="ConfirmSelectionMenuController.PreviewRedoButtonPressed"/>
        /// </summary>
        public void OnMountRedo()
        {
            currentMounter.OnMountRedo();
        }

        /// <summary>
        /// Invoked when the mounting task is completed. Some tasks can have continuous
        /// subtasks, therefore this method gets invoked when all the subtasks are done.
        /// </summary>
        /// <param name="mountingTask">Relevant MountingTask</param>
        public void OnMountingTaskComplete(MountingTask mountingTask)
        {
            MountingTaskCompleted(mountingTask);
        }

        /// <summary>
        /// Move a box by clicking on it via <see cref="EditMountedObject"/>
        /// </summary>
        /// <param name="task">Relevant MountingTask</param>
        public void OnMountableMove(BoxMountingTask task)
        {
            isEditingViaScene = true;
            currentMountingTask = task;
            currentMounter = boxMounter;

            // Given that the learner is able to move a Mounted Box through the Scene,
            // we need to keep the information in the ConfirmSelectionMenu synced
            ConfirmSelectionInfo cfi = itemSelectionUI.GenerateSelectionInfo(task.SelectedMountable.Name, task.TaskName);
            ConfirmInfoChanged?.Invoke(cfi);
            MoveMountable(boxMounter, task);
        }

        /// <summary>
        /// Replace a mountable by clicking on it via <see cref="EditMountedObject"/>
        /// </summary>
        /// <param name="mountingTask">Relevant MountingTask</param>
        public void OnMountableReplace(MountingTask mountingTask)
        {
            isEditingViaScene = true;
            currentMountingTask = mountingTask;

            if (mountingTask is BoxMountingTask)
            {
                ShowEquipmentSelectionMenu?.Invoke(mountingTask.TaskName);
            }
            else if (mountingTask is CableMountingTask)
            {
                ShowSupplyCableSelectionMenu?.Invoke(mountingTask.TaskName);
            }
            else if (mountingTask is WireMountingTask wireMountingTask)
            {
                wireMounter.ShowTerminationOptions(wireMountingTask);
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

        private void PlaceMountableAutomatic(IAutomaticPlaceable placeable, MountingTask mountingTask)
        {
            placeable.AutomaticMountablePlace(mountingTask);
            MountingTaskCompleted(mountingTask);
        }

        // Both conditional blocks in this function are performing almost identical options, can
        // likely genericize by providing a type and a list of callbacks
        private void MountingTaskCompleted(MountingTask task)
        {
            completedMountingTasks.Add(task);

            if (task is BoxMountingTask)
            {
                Task newDefaultUITaskTab = DetermineWhichTask(task,
                    completedMountingTasks,
                    itemSelectionUI.TaskTabs);
                UpdateNewDefaultItemSelectionTab?.Invoke(newDefaultUITaskTab);

                int completedTaskCount = completedMountingTasks.OfType<BoxMountingTask>().Count();
                taskSelectionUI.SetMountingCompleteTasksNum(completedTaskCount);

                if (HasAllBoxMountingTasksCompleted())
                {
                    BoxMountingTasksCompleted?.Invoke();
                }
            }
            else if (task is CableMountingTask cableMountingTask)
            {
                Task newDefaultUITaskTab = DetermineWhichTask(task,
                    completedMountingTasks,
                    supplyCableSelectionUI.TaskTabs);
                UpdateNewDefaultCableSelectionTab?.Invoke(newDefaultUITaskTab);

                int completedTaskCount = completedMountingTasks.OfType<CableMountingTask>().Count();
                taskSelectionUI.SetSupplyCableCompletedTasksNum(completedTaskCount);
                runSupplyCableUI.UpdateSupplyToBoxesCompleteTasksNum(completedTaskCount);
                feedbackHandler.CheckRunSupplyCableTaskForFeedback(cableMountingTask);
                
                // Given that we are able to edit supply cable tasks when terminating wires,
                // we only need to update the status of the next workflow when we are mounting the last
                // supply cable task for the first time
                if (HasAllSupplyCableTasksCompleted() && isMountingFirstTime)
                {
                    // Indicates the status of the next workflow
                    SupplyCableTasksCompleted?.Invoke();
                }

            }
            else if (task is WireMountingTask wireMountingTask)
            {
                int completedWireMountingTasks = completedMountingTasks.OfType<WireMountingTask>().Count();
                int completedCableMountingTasks = completedMountingTasks.OfType<CableMountingTask>().Count();
                taskSelectionUI.SetSupplyCableCompletedTasksNum(completedCableMountingTasks +
                                                                   completedWireMountingTasks);
                runSupplyCableUI.UpdateTerminateCompleteTasksNum(completedWireMountingTasks);
                
                // Call event to invoke the feedback
                feedbackHandler.ProcessTerminationWireForFeedback(wireMountingTask);

                if (HasAllWireMountingTasksCompleted())
                {
                    TerminateCableTasksCompleted?.Invoke();
                }
            }
            
            MountedObjectMap[task.SelectedMountable] = task;
            isEditingViaScene = false;
            currentMountingTask = null;
            currentMounter = null;
        }
      
        /// <summary>
        /// Checks if all box mounting tasks have been completed
        /// </summary>
        /// <returns>True if the count of completed tasks equals the total number of tasks, false otherwise.</returns>
        private bool HasAllBoxMountingTasksCompleted()
        {
            int completionCount = completedMountingTasks.OfType<BoxMountingTask>().Count();
            return completionCount == allMountingTasksMap.Values.OfType<BoxMountingTask>().Count();
        }

        /// <summary>
        /// Checks if all cable mounting tasks have been completed
        /// </summary>
        /// <returns>True if the count of completed tasks equals the total number of tasks, false otherwise.</returns>
        private bool HasAllSupplyCableTasksCompleted()
        {
            int completionCount = completedMountingTasks.OfType<CableMountingTask>().Count();
            return completionCount == allMountingTasksMap.Values.OfType<CableMountingTask>().Count();
        }
        
        /// <summary>
        /// Checks if all wire mounting tasks have been completed
        /// </summary>
        /// <returns>True if the count of completed tasks equals the total number of tasks, false otherwise.</returns>
        private bool HasAllWireMountingTasksCompleted()
        {
            int completionCount = completedMountingTasks.OfType<WireMountingTask>().Count();
            return completionCount == allMountingTasksMap.Values.OfType<WireMountingTask>().Count();
        }
        
        private void FillListWithDisabableMountTaskOptions()
        {
            foreach (BoxMountingTask mountTask in allMountingTasksMap.Values.OfType<BoxMountingTask>())
            {
                List<MountableName> taskDisablableOptions = new();
                foreach (var mountOption in mountTask.MountableOptions)
                {
                    taskDisablableOptions.Add(mountOption);
                }

                taskDisablableOptions.Remove(mountTask.CorrectMountable);
                disableableItemOptionsDict.Add(mountTask.TaskName, taskDisablableOptions);
            }

            foreach(CableMountingTask mountTask in allMountingTasksMap.Values.OfType<CableMountingTask>())
            {
                List<MountableName> taskDisablableOptions = new();
                foreach (var mountOption in mountTask.MountableOptions)
                {
                    taskDisablableOptions.Add(mountOption.SecuredCables.Name);
                }

                taskDisablableOptions.Remove(mountTask.CorrectMountable.Name);
                disableableItemOptionsDict.Add(mountTask.TaskName, taskDisablableOptions);
            }
        }

        private void DisableTaskOption(Task task, MountableName mountableName, TabbedTaskMenuController taskMenuController)
        {
            if(disabledTaskOption[task].Count() != 0)
            {
                MountableName previousMountable = disabledTaskOption[task].First();
                taskMenuController.SetTaskOptionEnabled(task, previousMountable, true);
                disabledTaskOption[task].Remove(previousMountable);
            }
            
            disableableItemOptionsDict[task].Remove(mountableName);
            taskMenuController.SetTaskOptionEnabled(task, mountableName, false); 
            disabledTaskOption[task].Add(mountableName);
        }


        // This function seems to only refer to Box Mounting tasks.
        // Needs to either specifically reference BoxMounting or be made generic for all task feedback
        public void CompleteAndDisplayFeedback()
        {
            int tasksCorrect = 0;
            foreach (var kvp in allMountingTasksMap)
            {
                if (kvp.Value is not BoxMountingTask mountingTask) { continue; }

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
                boxMountingTaskCorrectlyCompleted = true;
                BoxMountingTasksCorrect?.Invoke();
                SetupCableTask();
            }
            else
            {
                int completionCount = completedMountingTasks.OfType<BoxMountingTask>().Count();
                taskSelectionUI.SetMountingCompleteTasksNum(completionCount);
            }
        }

        private void SetupCableTask()
        {
            taskSelectionUI.SetSelectAndMountBtnState(false);
            taskSelectionUI.SetMountingCompleteTasksNum(TotalMountingTasks);
            taskSelectionUI.SetMountingTaskBtnStatus(WorkflowStatus.Complete);
            taskSelectionUI.SetSupplyTaskBtnStatus(WorkflowStatus.Available);
            taskSelectionUI.SetRunSupplyCableBtnState(true);
        }

        private Task DetermineWhichTask(MountingTask taskToDefault, HashSet<MountingTask> completedTasks,
            List<Task> mountableUITabOrderLeftToRightList)
        {
            Task defaultScreen = Task.None;

            if (completedTasks.Contains(taskToDefault))
            {
                foreach (Task task in mountableUITabOrderLeftToRightList)
                {
                    if (!completedTasks.Contains(allMountingTasksMap[task]) &&
                        task != Task.None &&
                        task != taskToDefault.TaskName)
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
            if(!boxMountingTaskCorrectlyCompleted)
            {
                foreach (BoxMountingTask mountTask in allMountingTasksMap.Values.OfType<BoxMountingTask>())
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
                    Debug.Log("current selected cable" + mountTask.SelectedMountable.Name);
                    Debug.Log("current mountable to check cable" + mountTask.TaskName);
                    if (mountAndLocationCorrect)
                    {
                        itemSelectionUI.SetTaskOptionsEnabled(mountTask.TaskName, false);
                        mountTask.Action = MountableAction.None;
                    }
                    else if (mountCorrectAndLocationIncorrect)
                    {
                        // Sets all options disabled except for the selected element
                        itemSelectionUI.SetTaskOptionEnabledInvert(mountTask.TaskName, mountTask.SelectedMountable.Name, true);
                        mountTask.Action = MountableAction.Move;
                    }
                    else if (mountIncorrectAndLocationCorrect)
                    {
                        DisableTaskOption(mountTask.TaskName, mountTask.SelectedMountable.Name, itemSelectionUI);
                        mountTask.Action = MountableAction.Replace;
                    }
                    else if (mountAndLocationIncorrect)
                    {
                        mountTask.Action = MountableAction.Move | MountableAction.Replace;
                        DisableTaskOption(mountTask.TaskName, mountTask.SelectedMountable.Name, itemSelectionUI);

                    }

                }
            }
            else if(HasAllSupplyCableTasksCompleted())
            {
                foreach (CableMountingTask mountTask in allMountingTasksMap.Values.OfType<CableMountingTask>())
                {
                    var cableMountCorrect = mountTask.SelectedMountable.Name == mountTask.CorrectMountable.Name;
                    Debug.Log("current selected cable" + mountTask.SelectedMountable.Name);
                    Debug.Log("current mountable to check cable" + mountTask.TaskName);
                    if (cableMountCorrect)
                    {
                        supplyCableSelectionUI.SetTaskOptionsEnabled(mountTask.TaskName, false);
                    }
                    else
                    {
                        DisableTaskOption(mountTask.TaskName, mountTask.SelectedMountable.Name, supplyCableSelectionUI);
                    }

                }
            }
           
        }
        
        
        /// <summary>
        /// Method that skips box mounting task by simulating the workflow of mounting the correct boxes and correct
        /// locations for completing the task.
        /// </summary>
        public void SkipBoxMountingTask()
        {
            if (boxMountingTaskCorrectlyCompleted)
            {
                Debug.Log("Already finished task");
                return;
            } 
            // Loop through Total Mounting Tasks Number
            currentMounter = boxMounter;
            foreach (BoxMountingTask boxMountingTask in allMountingTasksMap.Values.OfType<BoxMountingTask>())
            {
                // Setup the Mounting Task
                currentMountingTask = boxMountingTask;
                boxMountingTask.SelectedLocation = boxMountingTask.CorrectLocation;
                boxMountingTask.RequestedMountableName = boxMountingTask.CorrectMountable;
                
                PlaceMountableAutomatic(boxMounter, boxMountingTask);
            }
            SupervisorFeedbackHandler();
            CompleteAndDisplayFeedback();
            DisableContractorFeedback?.Invoke(false);
        }

        private void SkipCableMountingSubTask()
        {
            // TODO skip the cable mounting task + Quizzes, this requires getting the selected name of the cable   
        }

        private void SkipCableTerminationSubTask()
        {
            // TODO skip termination quiz + termination of wires
        }

    }
}