using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class FeedbackHandler : MonoBehaviour
    {
        private Dictionary<Task, List<InteractableWire>> taskWireMap = new();
        
        public void SupplyCableTaskFeedbackInit()
        {
            FetchInteractableWires();
        }
        
        // TODO Update this method to work with the UI, this is placeholder method to showcase
        private void FeedbackDataToUI(FeedbackScriptableObject[] feedbacks, MountingTask mountingTask)
        {
            if(feedbacks == null){return;}
            if (feedbacks.Length != 0)
            {
                foreach (var fb in feedbacks)
                {
                      string taskName = mountingTask.TaskName.ToDescription();
                      string violationCode = feedbacks[0].CodeViolation; 
                      string description = feedbacks[0].FeedbackDescription;
                      
                      if (violationCode == string.Empty)
                      {
                          // TODO update with violation code, task name 
                      }
                      else if (description == string.Empty)
                      {
                          // TODO update with description only
                      }
                      Debug.Log($"Task Name: {taskName}\nViolation Code: {violationCode}\nDescription : {description}");
                }
            }
            else
            {
                Debug.Log("No Feedback attached");
            }
        }
        
        /// <summary>
        ///  Go through all mounting tasks that are relevant and updates feedback data for them for UI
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
                else if(task is CableMountingTask cableMountingTask)
                {
                    CheckRunSupplyCableTaskForFeedback(cableMountingTask);
                }
            }
        }

        /// <summary>
        ///  Checks if correct or not and handles feedback according to that
        /// </summary>
        /// <param name="task"></param>
        public void CheckRunSupplyCableTaskForFeedback(CableMountingTask task)
        {
            // Get the supply cables 
            Debug.Log($"Selected Cable{task.SelectedMountable}");
            
            if (task.SelectedMountable == task.CorrectMountable)
            {
                Debug.Log($"The Supply Cable is Correct");
            }
            else
            {
                FeedbackDataToUI(task.SelectedMountable.FeedbackScriptableObject, task);
            }
            
        }
        
        /// <summary>
        ///  Checks if termination wires correct or not and handles feedback according to that with special case for
        ///  Gang Box task
        /// </summary>
        /// <param name="wireMountingTask"></param>
        public void ProcessTerminationWireForFeedback(WireMountingTask wireMountingTask)
        {
            if (wireMountingTask is GangBoxWireMountingTask gangBoxWireMountingTask)
            {
                List<InteractableWire> interactableWires = taskWireMap[gangBoxWireMountingTask.TaskName];
                foreach (GangBoxConductor wire in interactableWires)
                {
                    var conductorSelection =
                        gangBoxWireMountingTask.GangBoxSelectedOptionsMap[wire.ConnectedBox];

                    bool MatchingInteractableWireFound = conductorSelection.TerminationOption == wire.Option &&
                                                         conductorSelection.Conductor == wire.Name;
                    if (MatchingInteractableWireFound)
                    {
                        VerifyAndProvideFeedback(wire, gangBoxWireMountingTask, wire.Name);
                    }
                }                
                return; 
            }
   
            wireMountingTask.SelectedOptionsMap.TryGetValue((MountableName.BondWire), out InteractableWire bondWire);
            wireMountingTask.SelectedOptionsMap.TryGetValue((MountableName.NeutralWire), out InteractableWire neutralWire);
            wireMountingTask.SelectedOptionsMap.TryGetValue((MountableName.HotWire), out InteractableWire hotWire);
            
            VerifyAndProvideFeedback(bondWire, wireMountingTask, MountableName.BondWire);
            VerifyAndProvideFeedback(neutralWire, wireMountingTask, MountableName.NeutralWire);
            VerifyAndProvideFeedback(hotWire, wireMountingTask, MountableName.HotWire);
        }
        
        void VerifyAndProvideFeedback(InteractableWire wire, WireMountingTask task, MountableName name)
        {
            if (!VerifyInteractableWireCorrect(wire, task, name))
            {
                FeedbackDataToUI(wire.FeedbackScriptableObject, task);
            }
            else
            {
                Debug.Log($"{wire.Name.ToString()} is Correct");
            }
        }
        
        void VerifyAndProvideFeedback(GangBoxConductor wire, GangBoxWireMountingTask task, MountableName name)
        {
            if (!VerifyConductorWireCorrect(wire, task))
            {
                FeedbackDataToUI(wire.FeedbackScriptableObject, task);
            }
            else
            {
                Debug.Log($"{wire.Name.ToString()} is Correct");
            }
        }
        
        private bool VerifyInteractableWireCorrect(InteractableWire interactableWire, WireMountingTask task, MountableName wireTypeToCheck)
        {
            if (interactableWire.Option == task.CorrectOptionsMap[wireTypeToCheck])
            {
                return true; 
            }
            return false;
        }
        
        private bool VerifyConductorWireCorrect(GangBoxConductor interactableWire, GangBoxWireMountingTask task)
        {
            bool isConductorCorrect = interactableWire.Option == task.GangBoxCorrectOptionsMap[interactableWire.ConnectedBox].TerminationOption &&
                                      interactableWire.Name == task.GangBoxCorrectOptionsMap[interactableWire.ConnectedBox].Conductor;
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
