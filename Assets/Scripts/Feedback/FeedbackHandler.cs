using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class FeedbackHandler : MonoBehaviour
    {
        // Possibly replace these references with the TaskMenuRouter since it holds all relevant UI controller references
        [SerializeField] private TaskSelectionMenuController taskSelectionUI;
        [SerializeField] private TabbedTaskMenuController itemSelectionUI;
        [SerializeField] private TabbedTaskMenuController supplyCableSelectionUI;
        [SerializeField] private RunSupplyCableMenuController runSupplyCableUI;
        [SerializeField] private TerminateCablesMenuController terminateCablesMenuController;
        [SerializeField] private TerminateGangBoxSubMenuController terminateGangBoxSubMenuController;

        private readonly Dictionary<Task, MountingTask> allMountingTasksMap = new();
        
        private readonly Dictionary<Task, HashSet<MountableName>> disabledTaskOption = new();
        
        public UnityEvent<Dictionary<Task, List<RoughInFeedbackInformation>>> TaskFeedbackProcessed = new();
        
        private Dictionary<Task, List<InteractableWire>> taskWireMap = new();
        
        private Dictionary<Task, List<RoughInFeedbackInformation>> taskFeedbackMap = new();

        private HashSet<WireMountingTask> correctlyCompletedWireMountingTasks = new HashSet<WireMountingTask>();
        
        private HashSet<CableMountingTask> correctlyCompletedSupplyTasks = new HashSet<CableMountingTask>();
        
        public int TotalSubGangBoxTasks { get; private set; }
        public int TotalBoxMountingTasks { get; private set; }
        public int TotalTerminationTasks { get; private set; }
        public int TotalSupplyCableTasks { get; private set; }
        public int TotalSupplyCablesTasksCorrectlyCompleted { get; private set; }
        public int TotalSubGangBoxTasksCorrectlyCompleted { get; private set; }

        public bool AllSupplyCablesTasksCorrectlyCompleted { get; private set; } = false;
        public bool AllTerminationTasksCorrectlyComplete { get; private set; } = false;


        public void Awake()
        {
            MountingTask[] mountingTasks =
                FindObjectsByType<MountingTask>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (MountingTask mountingTask in mountingTasks)
            {
                switch (mountingTask)
                {
                    case BoxMountingTask:
                        TotalBoxMountingTasks++;
                        break;
                    case CableMountingTask:
                        TotalSupplyCableTasks++;
                        break;
                    case GangBoxWireMountingTask:
                        TotalSubGangBoxTasks++;
                        TotalTerminationTasks++;
                        break;
                    case WireMountingTask:
                        // As device connection tasks reuse WireMountingTasks, we filter termination tasks by
                        // their TaskName enum values
                        if (mountingTask.TaskName < DeviceMountingTask.FirstDeviceConnectionMember)
                        {
                            TotalTerminationTasks++;
                        }
                        else
                        {
                            continue;
                        }
                        break;
                }

                allMountingTasksMap.Add(mountingTask.TaskName, mountingTask);
            }
            
            foreach (var task in allMountingTasksMap.Keys)
            {
                disabledTaskOption.Add(task, new HashSet<MountableName>());
            }
        }

        public void SupplyCableTaskFeedbackInit()
        {
            FetchInteractableWires();
        }
        
        
                /// <summary>
        /// Method That handles GC Invokes and updates the status of the mounting task.
        /// Invoked by <see cref="ReminderDialog.ConfirmButtonPressed"/>
        /// </summary>
        public void ProcessMountBoxesTasks()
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

        public void DisableTaskOption(Task task, MountableName mountableName, TabbedTaskMenuController taskMenuController)
        {
            if(disabledTaskOption[task].Count() != 0)
            {
                MountableName previousMountable = disabledTaskOption[task].First();
                taskMenuController.SetTaskOptionEnabled(task, previousMountable, true);
                disabledTaskOption[task].Remove(previousMountable);
            }
            taskMenuController.SetTaskOptionEnabled(task, mountableName, false); 
            disabledTaskOption[task].Add(mountableName);
        }
                
        public void ProcessRunSupplyCableTasks()
        {
            foreach (CableMountingTask mountTask in allMountingTasksMap.Values.OfType<CableMountingTask>())
            {
                if (correctlyCompletedSupplyTasks.Contains(mountTask))
                {
                    continue;
                }
                var cableMountCorrect = mountTask.SelectedMountable.Name == mountTask.CorrectMountable.Name;
                Debug.Log("current selected cable" + mountTask.SelectedMountable.Name);
                Debug.Log("current mountable to check cable" + mountTask.TaskName);
                if (cableMountCorrect)
                {
                    supplyCableSelectionUI.SetTaskOptionsEnabled(mountTask.TaskName, false);
                    correctlyCompletedSupplyTasks.Add(mountTask);
                    TotalSupplyCablesTasksCorrectlyCompleted += 1;
                }
                else
                {
                    DisableTaskOption(mountTask.TaskName, mountTask.SelectedMountable.Name, supplyCableSelectionUI);
                }

            }

            if (TotalSupplyCablesTasksCorrectlyCompleted == TotalSupplyCableTasks)
            {
                runSupplyCableUI.SetConnectCablesBtnStatus(WorkflowStatus.Complete);
                runSupplyCableUI.SetConnectCablesBtnState(false);
                AllSupplyCablesTasksCorrectlyCompleted = true;
            }
        }

        public void ProcessTerminationTasks()
        {
            IEnumerable<WireMountingTask> wireMountingTasks = allMountingTasksMap.Values.OfType<WireMountingTask>();
            foreach (WireMountingTask mountTask in wireMountingTasks)
            {
                if (correctlyCompletedWireMountingTasks.Contains(mountTask))
                {
                    // Skip processing
                    continue;
                }
                
                ProcessTerminationWireForFeedback(mountTask);
                AddTerminationCurrentSelectedOrbOptionsToDisableList();
                if (!mountTask.IsCorrect()) continue;
                
                if (mountTask is GangBoxWireMountingTask gangBoxWireMountingTask)
                {
                    terminateGangBoxSubMenuController.SetTerminateTaskBtnEnabled
                        (gangBoxWireMountingTask, false);
                    TotalSubGangBoxTasksCorrectlyCompleted += 1;

                    correctlyCompletedWireMountingTasks.Add(mountTask);
                    if (TotalSubGangBoxTasksCorrectlyCompleted == TotalSubGangBoxTasks)
                    {
                        terminateCablesMenuController.SetTerminateTaskBtnEnabled(Task.TerminateGangBox, false);
                        // Pick a random wire from the task and make the host box non-interactable
                        MakeHostBoxNonInteractable(taskWireMap[mountTask.TaskName][0]);
                    }
                }
                else
                {
                    correctlyCompletedWireMountingTasks.Add(mountTask);
                    terminateCablesMenuController.SetTerminateTaskBtnEnabled(mountTask.TaskName, false);
                    // Pick a random wire from the task and make the host box non-interactable
                    MakeHostBoxNonInteractable(taskWireMap[mountTask.TaskName][0]);
                }
            }
            if (correctlyCompletedWireMountingTasks.Count == allMountingTasksMap.Values.OfType<WireMountingTask>().Count())
            {
                AllTerminationTasksCorrectlyComplete = true;
                runSupplyCableUI.SetTerminateCablesBtnStatus(WorkflowStatus.Complete);
                runSupplyCableUI.SetTerminateCablesBtnState(false);
            }

        }

        private void MakeHostBoxNonInteractable(InteractableWire wire)
        {
            // Disabling the collider instead of switching the layer because when going back from
            // termination view, the layer will switched back to Default. Since we will not interact with
            // boxes after termination tasks, disabling the collider should not cause any issues.
            wire.GetComponentInParent<BoxCollider>().enabled = false;
        }

        private bool TryGetFeedbackData(FeedbackScriptableObject[] feedbacks, MountingTask mountingTask,
            out List<RoughInFeedbackInformation> feedbackList)
        {
            feedbackList = new List<RoughInFeedbackInformation>();

            if (feedbacks == null || feedbacks.Length == 0)
            {
                Debug.LogError($"No feedback attached for {mountingTask.TaskName}");
                return false;
            }

            foreach (var fb in feedbacks)
            {
                Task task = mountingTask.TaskName;
                string violationCode = fb.CodeViolation;
                string description = fb.FeedbackDescription;

                RoughInFeedbackInformation feedback = new()
                {
                    Task = task,
                    CodeViolation = violationCode,
                    FeedbackDescription = description
                };

                feedbackList.Add(feedback);
            }

            return true;
        }

        /// <summary>
        ///     Go through all mounting tasks that are relevant and updates feedback data for them for UI
        /// </summary>
        /// <param name="wireMountingTasks"></param>
        public void HandleAllSupplyCableFeedback(List<MountingTask> wireMountingTasks)
        {
            foreach (var task in wireMountingTasks)
            {
                if (task is WireMountingTask wireMountingTask)
                {
                    ProcessTerminationWireForFeedback(wireMountingTask);
                }
                else if (task is CableMountingTask cableMountingTask)
                {
                    CheckRunSupplyCableTaskForFeedback(cableMountingTask);
                }
            }
        }

        /// <summary>
        ///     Checks if correct or not and handles feedback according to that
        /// </summary>
        /// <param name="task"></param>
        public void CheckRunSupplyCableTaskForFeedback(CableMountingTask task)
        {
            if (!correctlyCompletedSupplyTasks.Contains(task))
            {
                // Get the supply cables 
                taskFeedbackMap.TryAdd(task.TaskName, new List<RoughInFeedbackInformation>());
                taskFeedbackMap[task.TaskName].Clear();

                if (task.SelectedMountable != task.CorrectMountable)
                {
                    if (TryGetFeedbackData(task.SelectedMountable.FeedbackScriptableObject, task,
                            out List<RoughInFeedbackInformation> copy))
                    {
                        taskFeedbackMap[task.TaskName] = copy;
                    }
                }

                TaskFeedbackProcessed?.Invoke(taskFeedbackMap);
            }
        }

        /// <summary>
        ///     Checks if termination wires correct or not and handles feedback according to that with special case for
        ///     Gang Box task
        /// </summary>
        /// <param name="wireMountingTask"></param>
        public void ProcessTerminationWireForFeedback(WireMountingTask wireMountingTask)
        {
            List<RoughInFeedbackInformation> feedbacks = new();
            
            if (wireMountingTask is GangBoxWireMountingTask gangBoxWireMountingTask)
            {
                List<InteractableWire> interactableWires = taskWireMap[gangBoxWireMountingTask.TaskName];
                foreach (GangBoxConductor wire in interactableWires)
                {
                    var conductorSelection =
                        gangBoxWireMountingTask.GangBoxSelectedOptionsMap[wire.ConnectedBox];

                    bool matchingInteractableWireFound = conductorSelection.TerminationOption == wire.Option &&
                                                         conductorSelection.Conductor == wire.Name;
                    if (matchingInteractableWireFound)
                    {
                        HandleWireFeedbackTuple(VerifyAndGatherFeedback(wire, gangBoxWireMountingTask, wire.Name),
                            feedbacks);
                    }
                }
                
                HandleWireFeedbackList(wireMountingTask, feedbacks);

                return;
            }

            wireMountingTask.SelectedInteractableWiresOptionsMap.TryGetValue((MountableName.BondWire), out InteractableWire bondWire);
            wireMountingTask.SelectedInteractableWiresOptionsMap.TryGetValue((MountableName.NeutralWire),
                out InteractableWire neutralWire);
            wireMountingTask.SelectedInteractableWiresOptionsMap.TryGetValue((MountableName.HotWire), out InteractableWire hotWire);

            HandleWireFeedbackTuple(VerifyAndGatherFeedback(bondWire, wireMountingTask, MountableName.BondWire), feedbacks);
            HandleWireFeedbackTuple(VerifyAndGatherFeedback(neutralWire, wireMountingTask, MountableName.NeutralWire), feedbacks);
            HandleWireFeedbackTuple(VerifyAndGatherFeedback(hotWire, wireMountingTask, MountableName.HotWire), feedbacks);
            HandleWireFeedbackList(wireMountingTask, feedbacks);
        }

        private Tuple<bool, RoughInFeedbackInformation> VerifyAndGatherFeedback(InteractableWire wire, WireMountingTask task, MountableName name)
        {
            bool interactableWireCorrect = false;
            RoughInFeedbackInformation wireFeedback = default;
            
            if (!VerifyInteractableWireCorrect(wire, task, name))
            {
                TryGetFeedbackData(wire.FeedbackScriptableObject, task, out List<RoughInFeedbackInformation> copy);
                
                wireFeedback = copy.First();
                TranslateFeedback(name, ref wireFeedback);
            }
            else
            {
                wire.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
                interactableWireCorrect = true;
            }
            
            return new Tuple<bool, RoughInFeedbackInformation>(interactableWireCorrect, wireFeedback);
        }

        private Tuple<bool, RoughInFeedbackInformation> VerifyAndGatherFeedback(GangBoxConductor wire, GangBoxWireMountingTask task, MountableName name)
        {
            bool interactableWireCorrect = false;
            RoughInFeedbackInformation wireFeedback = default;
            
            if (!VerifyConductorWireCorrect(wire, task))
            {
                TryGetFeedbackData(wire.FeedbackScriptableObject, task, out List<RoughInFeedbackInformation> copy);
                
                wireFeedback = copy.First();
                TranslateFeedback(wire, name, ref wireFeedback);
            }
            else
            {
                wire.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
                interactableWireCorrect = true;
            }
            
            return new Tuple<bool, RoughInFeedbackInformation>(interactableWireCorrect, wireFeedback);
        }

        private void TranslateFeedback(MountableName wireType, ref RoughInFeedbackInformation feedback)
        {
            string wireTypeFriendlyName = wireType.ToDescription();
            
            if (!string.IsNullOrEmpty(feedback.CodeViolation))
            {
                feedback.CodeViolation = $"<b>{wireTypeFriendlyName}:</b> {feedback.CodeViolation}";
            }
            
            if (!string.IsNullOrEmpty(feedback.FeedbackDescription))
            {
                feedback.FeedbackDescription = $"<b>{wireTypeFriendlyName}:</b> {feedback.FeedbackDescription}";
            }
        }
        
        private void TranslateFeedback(GangBoxConductor wire, MountableName wireType, ref RoughInFeedbackInformation feedback)
        {
            string wireTypeFriendlyName = wireType.ToDescription();
            string connectedBox = GetConnectedBoxFromConductor(wire);
            
            if (!string.IsNullOrEmpty(feedback.CodeViolation))
            {
                feedback.CodeViolation = $"<b>{wireTypeFriendlyName} from {connectedBox}:</b> {feedback.CodeViolation}";
            }
            
            if (!string.IsNullOrEmpty(feedback.FeedbackDescription))
            {
                feedback.FeedbackDescription = $"<b>{wireTypeFriendlyName} from {connectedBox}:</b> {feedback.FeedbackDescription}";
            }
        }
        
        private string GetConnectedBoxFromConductor(GangBoxConductor wire)
        {
            string connectedBox = "";
            
            switch (wire.ConnectedBox)
            {
                // Outlet
                case MountableName.DeviceBox:
                    connectedBox = "Outlet";
                    break;
                // Light
                case MountableName.OctagonalBracketBox:
                    connectedBox = "Light";
                    break;
                // Fan
                case MountableName.FanBox:
                    connectedBox = "Fan";
                    break;
                // Gang
                case MountableName.Panel:
                    connectedBox = "Panel";
                    break;
            }

            return connectedBox;
        }
        
        private void HandleWireFeedbackTuple(Tuple<bool, RoughInFeedbackInformation> feedbackTuple, List<RoughInFeedbackInformation> feedbacks)
        {
            if (!feedbackTuple.Item1) // Wire selection is not correct
            {
                feedbacks.Add(feedbackTuple.Item2);
            }
        }

        private void HandleWireFeedbackList(WireMountingTask task, List<RoughInFeedbackInformation> feedbackList)
        {
            if (feedbackList == null)
            {
                return;
            }

            taskFeedbackMap.TryAdd(task.TaskName, new List<RoughInFeedbackInformation>());
            taskFeedbackMap[task.TaskName].Clear();

            if (feedbackList.Count != 0)
            {
                taskFeedbackMap[task.TaskName] = feedbackList;
            }

            TaskFeedbackProcessed?.Invoke(taskFeedbackMap);
        }

        private bool VerifyInteractableWireCorrect(InteractableWire interactableWire, WireMountingTask task,
            MountableName wireTypeToCheck)
        {
            if (interactableWire.Option == task.CorrectOptionsMap[wireTypeToCheck])
            {
                return true;
            }

            return false;
        }

        private bool VerifyConductorWireCorrect(GangBoxConductor interactableWire, GangBoxWireMountingTask task)
        {
            bool isConductorCorrect = interactableWire.Option ==
                                      task.GangBoxCorrectOptionsMap[interactableWire.ConnectedBox].TerminationOption &&
                                      interactableWire.Name ==
                                      task.GangBoxCorrectOptionsMap[interactableWire.ConnectedBox].Conductor;
            if (isConductorCorrect)
            {
                return true;
            }

            return false;
        }
        
        /// <summary>
        /// For each task it will add to the data structure the orbs that should be disabled
        /// </summary>
        public void AddTerminationCurrentSelectedOrbOptionsToDisableList()
        {
            foreach (var task in allMountingTasksMap.Values.OfType<WireMountingTask>())
            {  
                if (task is GangBoxWireMountingTask gangBoxWireMountingTask)
                {
                    // Clear if not empty
                    if ((gangBoxWireMountingTask.GangBoxOrbOptionsToDisable).Count != 0)
                    {
                        gangBoxWireMountingTask.GangBoxOrbOptionsToDisable.Clear(); 
                    }
                    foreach (var conductor in gangBoxWireMountingTask.GangBoxSelectedOptionsMap)
                    {
                        gangBoxWireMountingTask.GangBoxOrbOptionsToDisable.Add(conductor.Value.currentSelectedOrbOption);
                    }
                }
                else
                {
                    if (task.OptionsToDisable.Count != 0)
                    {
                        task.OptionsToDisable.Clear();
                    }
                    task.OptionsToDisable = new Dictionary<MountableName, WireTerminationOption>(task.SelectedOrbOptions);
                }
            }
        }
        

        private void FetchInteractableWires()
        {
            InteractableWire[] interactableWires =
                FindObjectsByType<InteractableWire>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (InteractableWire wire in interactableWires)
            {
                if (!taskWireMap.TryGetValue(wire.TerminationTask, out List<InteractableWire> wireList))
                {
                    taskWireMap[wire.TerminationTask] = new List<InteractableWire> { wire };
                }
                else
                {
                    wireList.Add(wire);
                }
            }
        }
    }
}