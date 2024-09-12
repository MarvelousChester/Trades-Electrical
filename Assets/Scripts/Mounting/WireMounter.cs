using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class WireMounter : Mounter
    {
        [field: SerializeField]
        public UnityEvent<bool> SetEnableOtherInteractables { get; private set; }= new();
        public UnityEvent<WireMountingTask> Previewing = new();
        public UnityEvent<ConfirmSelectionInfo> ShowConfirmationDialog = new();
        public UnityEvent<MountingTask> MountingFinalized = new();

        private readonly Dictionary<Task, List<WireTerminationOption>> taskOptionMap = new();
        private readonly Dictionary<Task, List<InteractableWire>> taskWireMap = new();
        private WireMountingTask previewingMountingTask;

        public void Init()
        {
            FetchTerminationOptions();
            FetchInteractableWires();
        }

        /// <summary>
        /// Initial mounting interaction. This can be considered as the entry point.
        /// This will show interactable wires to terminate.
        /// </summary>
        /// <param name="mountingTask">Relevant wire mounting task</param>
        public void ShowTerminationOptions(WireMountingTask mountingTask)
        {
            previewingMountingTask = mountingTask;

            // Show termination options (small yellow orbs in the box)
            SetActiveTerminationOptions(mountingTask, true);
            // Hide initial interactable wires
            SetActiveInitialWires(mountingTask, false);
        }

        public override void OnMountPreview(MountingTask mountingTask)
        {
            if (mountingTask is not WireMountingTask wireMountingTask)
            {
                Debug.LogError("Trying to preview an invalid wire");
                return;
            }

            // Hide termination options (yellow orbs)
            SetActiveTerminationOptions(wireMountingTask, false);

            InteractableWire wireToPreview = FindMatchingWire(wireMountingTask);
            wireMountingTask.SelectedMountable = wireToPreview;
            wireToPreview.gameObject.SetActive(true);

            OpenConfirmationDialog(wireMountingTask);
        }

        public override void OnMountConfirm()
        {
            MountableName selectedWire = previewingMountingTask.RequestedMountableName;
            TerminationOptionType selectedOption = previewingMountingTask.RequestedOptionType;
            previewingMountingTask.SelectedOptionsMap.Add(selectedWire, selectedOption);

            if (previewingMountingTask.SelectedOptionsMap.Count == previewingMountingTask.CorrectOptionsMap.Count)
            {
                // All wires in the box are terminated
                MountingFinalized?.Invoke(previewingMountingTask);
                SetEnableOtherInteractables.Invoke(true);
                previewingMountingTask = null;
            }
            else
            {
                // Some wires left to terminate, go back and preview them
                SetActiveInitialWires(previewingMountingTask, true);
            }
        }
        
        public override void OnMountRedo()
        {
            // Hide currently previewing wire
            previewingMountingTask.SelectedMountable.gameObject.SetActive(false);
            previewingMountingTask.SelectedMountable = null;

            SetActiveInitialWires(previewingMountingTask, true);
        }

        public void PrepareToPreview(WireMountingTask mountingTask)
        {
            Previewing?.Invoke(mountingTask);
            // Show initial wires
            SetActiveInitialWires(mountingTask, true);
            SetEnableOtherInteractables.Invoke(false);
        }

        /// <summary>
        /// Invoked when a learner clicks on a termination option in a box (small yellow orb)
        /// </summary>
        /// <param name="clickedOption">Selected termination option</param>
        public void OnTerminationOptionClick(TerminationOptionType clickedOption)
        {
            previewingMountingTask.RequestedOptionType = clickedOption;
            OnMountPreview(previewingMountingTask);
        }

        private void OpenConfirmationDialog(WireMountingTask task)
        {
            ConfirmSelectionInfo confirmInfo;
            confirmInfo.MainLabelText = UIHelper.ToDescription(task.RequestedMountableName);
            confirmInfo.SecondaryLabelText = UIHelper.ToDescription(task.TaskName);
            confirmInfo.IsPreviewing = true;

            ShowConfirmationDialog?.Invoke(confirmInfo);
        }

        private InteractableWire FindMatchingWire(WireMountingTask task)
        {
            List<InteractableWire> interactableWires = taskWireMap[task.TaskName];
            foreach (InteractableWire wire in interactableWires)
            {
                if (wire.Option == task.RequestedOptionType &&
                    wire.Name == task.RequestedMountableName)
                {
                    return wire;
                }
            }

            return null;
        }

        private void SetActiveTerminationOptions(WireMountingTask task, bool activate)
        {
            List<WireTerminationOption> terminationOptions = taskOptionMap[task.TaskName];
            foreach (var option in terminationOptions)
            {
                option.gameObject.SetActive(activate);
            }
        }

        private void SetActiveInitialWires(WireMountingTask task, bool activate)
        {
            List<InteractableWire> interactableWires = taskWireMap[task.TaskName];
            foreach (InteractableWire wire in interactableWires)
            {
                // Only activate wires that have not been mounted/selected
                if (!task.SelectedOptionsMap.ContainsKey(wire.Name) &&
                    wire.Option == TerminationOptionType.None)
                {
                    wire.gameObject.SetActive(activate);
                }
            }
        }

        private void FetchTerminationOptions()
        {
            WireTerminationOption[] terminationOptions =
                FindObjectsByType<WireTerminationOption>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (WireTerminationOption option in terminationOptions)
            {
                if (!taskOptionMap.TryGetValue(option.TerminationTask, out List<WireTerminationOption> optionsList))
                {
                    taskOptionMap[option.TerminationTask] = new List<WireTerminationOption>() {option};
                }
                else
                {
                    optionsList.Add(option);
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
                    taskWireMap[wire.TerminationTask] = new List<InteractableWire> {wire};
                }
                else
                {
                    wireList.Add(wire);
                }
            }
        }
    }
}
