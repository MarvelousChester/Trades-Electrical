using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using static VARLab.TradesElectrical.ObjectInteractionWidget;

namespace VARLab.TradesElectrical
{
    public class WireMounter : Mounter
    {
        [field: SerializeField]
        public UnityEvent<bool> SetEnableOtherInteractables { get; private set; }= new();
        public UnityEvent<Task> TaskUpdated = new();
        public UnityEvent<MountableName> MountableSelected = new();
        public UnityEvent<WireMountingTask> Previewing = new();
        public UnityEvent<ConfirmSelectionInfo> ShowConfirmationDialog = new();
        public UnityEvent<WireMountingTask> MountingFinalized = new();
        public UnityEvent<ToastMessageType, string, float> ShowFeedback = new();
        public UnityEvent ShowInteractionWidget = new();
        public UnityEvent HideInteractionWidget = new();
        public UnityEvent<ButtonType, Action> AddButton = new();
        public UnityEvent ResetCamera = new();
        public UnityEvent EnableTaskListButton = new();
        public UnityEvent<MountingTask> ReplacingWire = new();

        private static readonly MountableName[] TerminationSequence = new[]
        {
            MountableName.BondWire,
            MountableName.NeutralWire,
            MountableName.HotWire
        };

        private const string WrongWireFeedback = "Try again. Conductors must be terminated in correct order.";

        private readonly Dictionary<Task, List<WireTerminationOption>> taskOptionMap = new();
        private readonly Dictionary<Task, List<InteractableWire>> taskWireMap = new();
        private readonly Dictionary<Task, WireMountingTask> allWireMountingTaskMap = new();
        private WireMountingTask previewingMountingTask;
        private int currentTerminationIndex;
        private bool wireReplacingMode;
        private InteractableWire currentWire;
        private WireTerminationOption currentOption;

        private void Start()
        {
            WireMountingTask[] wireMountingTasks = FindObjectsByType<WireMountingTask>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            
            foreach (WireMountingTask wireMountingTask in wireMountingTasks)
            {
                allWireMountingTaskMap.Add(wireMountingTask.TaskName, wireMountingTask);
            }
        }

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
        public void PrepareToPreview(WireMountingTask mountingTask)
        {
            previewingMountingTask = mountingTask;
            Previewing?.Invoke(mountingTask);
            // Show initial wires
            SetActiveInitialWires(mountingTask, true);
            SetEnableOtherInteractables.Invoke(false);

            if (IsTerminationCompleted(mountingTask))
            {
                wireReplacingMode = true;
                ShowReviewInteractionUI();
            }
        }

        /// <summary>
        /// Invokes when clicking on an interactable wire
        /// </summary>
        /// <param name="mountingTask">Relevant wire mounting task</param>
        /// <param name="replacingWire">Wires will be replaced when clicking on termination options</param>
        public void ShowTerminationOptions(WireMountingTask mountingTask)
        {
            if (wireReplacingMode)
            {
                SetActiveTerminationOptions(mountingTask, true);
                SetActiveWires(mountingTask, false);
                return;
            }

            if (currentWire is not GangBoxConductor)
            {
                if (!ValidateTerminationSequence(mountingTask))
                {
                    return;
                }
            }

            currentTerminationIndex++;

            // Show termination options (small yellow orbs in the box)
            SetActiveTerminationOptions(mountingTask, true);
            // Hide interactable wires
            SetActiveWires(mountingTask, false);
        }

        /// <summary>
        /// Invoked when clicking on a termination option in a box (small yellow orb)
        /// </summary>
        /// <param name="clickedOption">Selected termination option</param>
        public void OnTerminationOptionClick(WireTerminationOption clickedOption)
        {
            currentOption = clickedOption;
            previewingMountingTask.RequestedOptionType = clickedOption.Option;
            OnMountPreview(previewingMountingTask);
        }

        public void OnHostBoxClick(Mountable mountable)
        {
            InteractableWire fetchedWire = mountable.GetComponentInChildren<InteractableWire>();
            if (!fetchedWire)
            {
                return;
            }

            // Mountable has interactable wires
            WireMountingTask task = allWireMountingTaskMap[fetchedWire.TerminationTask];
            PrepareToPreview(task);
        }

        public void OnInteractableWireClick(InteractableWire interactableWire)
        {
            currentWire = interactableWire;

            if (interactableWire.Option == TerminationOptionType.None)
            {
                MountableSelected?.Invoke(interactableWire.Name);
                return;
            }

            WireMountingTask task = allWireMountingTaskMap[interactableWire.TerminationTask];
            if (!IsTerminationCompleted(task) && currentWire is not GangBoxConductor)
            {
                ValidateTerminationSequence(task);
                return;
            }

            task.RequestedMountableName = interactableWire.Name;
            interactableWire.gameObject.SetActive(false);

            TaskUpdated?.Invoke(task.TaskName);
            ReplacingWire?.Invoke(task);
            HideInteractionWidget?.Invoke();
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

            if (wireToPreview is GangBoxConductor gangBoxConductor)
            {
                ((GangBoxWireMountingTask)wireMountingTask).PreviewingWireNut =
                    EnableCompatibleWireNut(gangBoxConductor);
            }

            SetWireInteractable(previewingMountingTask.SelectedMountable, false);

            OpenConfirmationDialog(wireMountingTask);
        }

        public override void OnMountConfirm()
        {
            MountableName selectedWire = previewingMountingTask.RequestedMountableName;
            TerminationOptionType selectedOption = previewingMountingTask.RequestedOptionType;

            if (previewingMountingTask is GangBoxWireMountingTask gangBoxWireTask)
            {
                gangBoxWireTask.GangBoxSelectedOptionsMap[((GangBoxConductor)currentWire).ConnectedBox] =
                    new GangBoxWireMountingTask.ConductorSelection(selectedWire, selectedOption);

                gangBoxWireTask.PreviewingWireNut = null;
            }
            else
            {
                previewingMountingTask.SelectedOptionsMap[selectedWire] = (InteractableWire)previewingMountingTask.SelectedMountable;
            }
            
            SetActiveWires(previewingMountingTask, true);
            SetWireInteractable(previewingMountingTask.SelectedMountable, true);

            if (wireReplacingMode)
            {
                wireReplacingMode = false;
                ShowInteractionWidget?.Invoke();
                return;
            }

            if (IsTerminationCompleted(previewingMountingTask))
            {
                // All wires in the box are terminated
                MountingFinalized?.Invoke(previewingMountingTask);
                ResetCamera?.Invoke();
                SetEnableOtherInteractables.Invoke(true);
                previewingMountingTask = null;
                currentTerminationIndex = 0;
                currentWire = null;
                currentOption = null;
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

            if (previewingMountingTask is GangBoxWireMountingTask gangBoxWireTask)
            {
                if (gangBoxWireTask.PreviewingWireNut)
                {
                    gangBoxWireTask.PreviewingWireNut.gameObject.SetActive(false);
                    gangBoxWireTask.PreviewingWireNut = null;
                }
            }

            SetActiveWires(previewingMountingTask, true);
            SetWireInteractable(previewingMountingTask.SelectedMountable, true);
            previewingMountingTask.SelectedMountable = null;

            if (wireReplacingMode)
            {
                ShowInteractionWidget?.Invoke();
                return;
            }

            currentTerminationIndex--;

            SetActiveInitialWires(previewingMountingTask, true);
        }

        private void SetWireInteractable(Mountable wire, bool interactable)
        {
            string layerMaskName = interactable ? "Default" : "Ignore Raycast";
            wire.gameObject.layer = LayerMask.NameToLayer(layerMaskName);
        }

        private bool ValidateTerminationSequence(WireMountingTask task)
        {
            bool isValid = task.RequestedMountableName == TerminationSequence[currentTerminationIndex];
            if (!isValid)
            {
                ShowFeedback?.Invoke(ToastMessageType.Error, WrongWireFeedback, 3f);
            }
            return isValid;
        }

        /// <summary>
        /// Determine if all wires are terminated in a box by a given wire mounting task
        /// </summary>
        /// <param name="task">A wire mounting task</param>
        /// <returns>Return true if all the wires are terminated in the relevant box</returns>
        private bool IsTerminationCompleted(WireMountingTask task)
        {
            bool ret;
            
            if (task is GangBoxWireMountingTask gangBoxWireTask)
            {
                ret = gangBoxWireTask.GangBoxSelectedOptionsMap.Values.All(
                    conductor => conductor.TerminationOption != TerminationOptionType.None);
            }
            else
            {
                ret = task.SelectedOptionsMap.Values.All(option => option != null);
            }
            return ret;
        }

        private void ShowReviewInteractionUI()
        {
            AddButton?.Invoke(ButtonType.GoBack, () =>
            {
                ResetCamera?.Invoke();
                EnableTaskListButton?.Invoke();
                SetEnableOtherInteractables.Invoke(true);
                previewingMountingTask = null;
                wireReplacingMode = false;
                currentWire = null;
                currentOption = null;
            });
            ShowInteractionWidget?.Invoke();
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
                if (currentWire is GangBoxConductor)
                {
                    if (wire is GangBoxConductor conductor)
                    {
                        if (conductor.ConnectedBox == ((GangBoxTerminationOption)currentOption).ConnectedBox &&
                            wire.Name == task.RequestedMountableName &&
                            wire.Option == task.RequestedOptionType)
                        {
                            return wire;
                        }
                    }
                }
                else if (wire.Option == task.RequestedOptionType &&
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
                if (option is GangBoxTerminationOption gangBoxTerminationOption)
                {
                    if (((GangBoxConductor)currentWire).ConnectedBox != gangBoxTerminationOption.ConnectedBox)
                    {
                        continue;
                    }
                }
                option.gameObject.SetActive(activate);
            }
        }

        private void SetActiveInitialWires(WireMountingTask task, bool activate)
        {
            List<InteractableWire> interactableWires = taskWireMap[task.TaskName];
            foreach (InteractableWire wire in interactableWires)
            {
                if (!activate)
                {
                    if (wire.Option == TerminationOptionType.None)
                    {
                        wire.gameObject.SetActive(false);
                    }
                    continue;
                }

                if (wire is GangBoxConductor gangBoxConductor)
                {
                    if (wire.Option == TerminationOptionType.None &&
                        task is GangBoxWireMountingTask gangBoxWireTask &&
                    gangBoxWireTask.GangBoxSelectedOptionsMap.TryGetValue(
                        gangBoxConductor.ConnectedBox, out GangBoxWireMountingTask.ConductorSelection selection) &&
                        selection.TerminationOption == TerminationOptionType.None)
                    {
                        wire.gameObject.SetActive(true);
                    }
                    continue;
                }

                // Only activate wires that have not been mounted/selected
                if (wire.Option == TerminationOptionType.None &&
                    task.SelectedOptionsMap.TryGetValue(wire.Name, out InteractableWire option) && option == null)
                {
                    wire.gameObject.SetActive(true);
                }
            }
        }

        private void SetActiveWires(WireMountingTask task, bool activate)
        {
            if (!activate)
            {
                WireNut[] wireNuts = FindObjectsByType<WireNut>(FindObjectsInactive.Include,
                                    FindObjectsSortMode.None);
                foreach (var wireNut in wireNuts)
                {
                    if (wireNut.TerminationTask != task.TaskName) { continue; }

                    wireNut.gameObject.SetActive(false);
                }
            }

            List<InteractableWire> interactableWires = taskWireMap[task.TaskName];
            foreach (InteractableWire wire in interactableWires)
            {
                if (!activate)
                {
                    wire.gameObject.SetActive(false);
                    continue;
                }

                if (task is GangBoxWireMountingTask gangBoxWireTask)
                {
                    if (wire is not GangBoxConductor gangBoxConductor) { continue; }
                    
                    foreach (var kvp in gangBoxWireTask.GangBoxSelectedOptionsMap)
                    {
                        MountableName connectedBox = kvp.Key;
                        GangBoxWireMountingTask.ConductorSelection conductor = kvp.Value;

                        // Only activate wires that have not been mounted/selected
                        if (gangBoxConductor.ConnectedBox == connectedBox &&
                            gangBoxConductor.Option == conductor.TerminationOption)
                        {
                            wire.gameObject.SetActive(true);
                            EnableCompatibleWireNut(gangBoxConductor);
                        }
                    }
                }
                // Only activate wires that have not been mounted/selected
                else if (task.SelectedOptionsMap.TryGetValue(wire.Name, out InteractableWire selected) && 
                         selected != null &&
                         selected.Option == wire.Option)
                {
                    wire.gameObject.SetActive(true);
                }
            }
        }

        private WireNut EnableCompatibleWireNut(GangBoxConductor gangBoxConductor)
        {
            if (gangBoxConductor.Option == TerminationOptionType.TiedToWireNutWithOthers)
            {
                WireNut[] wireNuts = FindObjectsByType<WireNut>(FindObjectsInactive.Include,
                    FindObjectsSortMode.None);
                foreach (WireNut wireNut in wireNuts)
                {
                    foreach (var compatibleConductor in wireNut.CompatibleConductors)
                    {
                        if (compatibleConductor == gangBoxConductor)
                        {
                            wireNut.gameObject.SetActive(true);
                            return wireNut;
                        }
                    }
                }
            }

            return null;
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
