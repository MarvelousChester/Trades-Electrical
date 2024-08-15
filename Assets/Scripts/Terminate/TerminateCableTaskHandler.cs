using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class TerminateCableTaskHandler : MonoBehaviour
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


        public bool IsDoingSubTask { get; private set; } = false;

        [SerializeField] private UnityEvent<Task> currentTaskUpdated = new();
        [SerializeField] private UnityEvent<TerminateCableTask> ViewTerminateBoxCamera = new();

        // TODO Set as private set but public get
        private Dictionary<Task, TerminateCableTask> terminateCableTaskMap { get; set; } = new();
        private Task currentTask = Task.None;

        private void Awake()
        {
            TerminateCableTask[] terminateCableTasks =
                FindObjectsByType<TerminateCableTask>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

            foreach (TerminateCableTask task in terminateCableTasks)
            {
                terminateCableTaskMap.Add(task.TaskName, task);
                Debug.Log(task.TaskName);
            }
        }

        private void CableTerminated()
        {
            if (CurrentTask == Task.None)
            {
                Debug.LogError("Trying to Terminate without a task!");
                return;
            }

            IsDoingSubTask = false;
        }

        public void OnTerminateTaskSelected(Task task)
        {
            CurrentTask = task;
            ViewTerminateBoxCamera?.Invoke(terminateCableTaskMap[currentTask]);
            SetEnabledTaskWires(task, true);
        }

        private void SetEnabledTaskWires(Task task, bool isEnable)
        {
            // TODO Disable Colidiers instead of gameobject itself
            foreach (WireSubTask wire in terminateCableTaskMap[task].Wires)
            {
                wire.gameObject.SetActive(isEnable);
            }
        }

        /// <summary>
        /// Invoked from <see cref="TerminationInteraction.Update"/>
        /// </summary>
        public void WireSelected(WireSubTask wire)
        {
            IsDoingSubTask = true;
            terminateCableTaskMap[currentTask].SelectedWire = wire;
            terminateCableTaskMap[currentTask].Status = TerminateTaskStatus.Editing;
            terminateCableTaskMap[currentTask].EnableCurrnetWiresTerminateCableOptions(true);
        }

        public void ReplaceWire(WireSubTask wire)
        {
            IsDoingSubTask = true;
            terminateCableTaskMap[currentTask].RemoveFinalizedWire(wire.Type);
            terminateCableTaskMap[currentTask].OrbSelected = null;
            terminateCableTaskMap[currentTask].EnableCurrnetWiresTerminateCableOptions(true);
        }

        /// <summary>
        /// Invoked from <see cref="TerminationInteraction.Update"/>
        /// </summary>
        public void OrbSelected(TerminateCableLocation location)
        {
            SetUpTerminateCableTaskDataForPlacement(location);
            PlaceCableInLocationOption(location);
        }

        private void SetUpTerminateCableTaskDataForPlacement(TerminateCableLocation location)
        {
            WireSubTask selectedWire = terminateCableTaskMap[currentTask].SelectedWire;
            terminateCableTaskMap[currentTask].OrbSelected = location;
            terminateCableTaskMap[currentTask].SelectedWire.WireAnchoredTo = location.wirePositionToMountWireOn;

            location.wirePositionToMountWireOn.AnchoredWired = selectedWire;
            location.wirePositionToMountWireOn.AnchoredWired.Status = TerminateTaskStatus.Editing;

            terminateCableTaskMap[currentTask].WireBeingPlaced = selectedWire;
            terminateCableTaskMap[currentTask].WireBeingPlaced.Type = selectedWire.Type;
        }

        private void PlaceCableInLocationOption(TerminateCableLocation location)
        {
            terminateCableTaskMap[currentTask].EnableCurrnetWiresTerminateCableOptions(false);
            terminateCableTaskMap[currentTask].EnableTerminateFinalOption(location);
            terminateCableTaskMap[currentTask].SelectedWire.gameObject.SetActive(false);
            CableTerminated();
        }


    }
}
