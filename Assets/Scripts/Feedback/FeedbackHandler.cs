using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace VARLab.TradesElectrical
{
    public class FeedbackHandler : MonoBehaviour
    {
        public UnityEvent<Dictionary<Task, List<RoughInFeedbackInformation>>> TaskFeedbackProcessed = new();
        
        private Dictionary<Task, List<InteractableWire>> taskWireMap = new();
        
        private Dictionary<Task, List<RoughInFeedbackInformation>> taskFeedbackMap = new();

        public void SupplyCableTaskFeedbackInit()
        {
            FetchInteractableWires();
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

            // is there ever a case where a single mountable has more than one feedback attached to it?
            foreach (var fb in feedbacks)
            {
                Task task = mountingTask.TaskName;
                string violationCode = fb.CodeViolation;
                string description = fb.FeedbackDescription;

                RoughInFeedbackInformation feedback = new ()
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
            // Get the supply cables 
            taskFeedbackMap.TryAdd(task.TaskName, new List<RoughInFeedbackInformation>());
            taskFeedbackMap[task.TaskName].Clear();
            
            if (task.SelectedMountable != task.CorrectMountable)
            {
                if (TryGetFeedbackData(task.SelectedMountable.FeedbackScriptableObject, task, out List<RoughInFeedbackInformation> copy))
                {
                    taskFeedbackMap[task.TaskName] = copy;
                }
            }
            
            TaskFeedbackProcessed?.Invoke(taskFeedbackMap);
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

            wireMountingTask.SelectedOptionsMap.TryGetValue((MountableName.BondWire), out InteractableWire bondWire);
            wireMountingTask.SelectedOptionsMap.TryGetValue((MountableName.NeutralWire),
                out InteractableWire neutralWire);
            wireMountingTask.SelectedOptionsMap.TryGetValue((MountableName.HotWire), out InteractableWire hotWire);
            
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
            
            // All termination wires for this task are correct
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