using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class CableMounter : MonoBehaviour, IMounter
    {
        public CableMountingTask CurrentMountingTask { private get; set; }

        [SerializeField] private UnityEvent<CableMountingTask> previewingCableSelection = new();
        [SerializeField] private UnityEvent<Task> openCableRouteSelection = new();
        [SerializeField] private UnityEvent mountingFinalized = new();

        private Mountable previewingMountable;
        private readonly Dictionary<CableMountingTask, Mountable> mountedCablesMap = new();

        /// <summary>
        /// Invoked by: <see cref="TaskHandler.previewCable"/>
        /// </summary>
        public void OnMountPreview(MountableName selectedMountable)
        {
            Mountable mountable = GetMountableFromMountableName(selectedMountable);

            if (mountable != null)
            {
                SwapPreviewingMountable(mountable);
                SetMountedCablesState(isMounted: false);
                previewingCableSelection?.Invoke(CurrentMountingTask);
                return;
            }
        }
        
        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.PreviewConfirmButtonPressed"/>
        /// </summary>
        public void OnMountConfirm()
        {
            FinalizeMountingCable();
        }

        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.PreviewRedoButtonPressed"/>
        /// </summary>
        public void OnMountRedo()
        {
            CurrentMountingTask.SelectedMountable = null;
            previewingMountable.gameObject.SetActive(false);
            SetMountedCablesState(isMounted: true);
            openCableRouteSelection?.Invoke(CurrentMountingTask.TaskName);
        }

        public void SwapMountedObject(MountableName mountableName)
        {
            Mountable mountable = GetMountableFromMountableName(mountableName);
            SwapPreviewingMountable(mountable);

            FinalizeMountingCable();
        }

        private Mountable GetMountableFromMountableName(MountableName selectedMountable)
        {
            // Sticking to the iterative method to find the mountable instead of using a data container like
            // a HashSet because the max number of cable selection options is going to be 3.
            foreach (Mountable mountable in CurrentMountingTask.MountableOptions)
            {
                if (mountable.Name == selectedMountable)
                {
                    return mountable;
                }
            }

            return null;
        }

        private void SwapPreviewingMountable(Mountable newMountable)
        {
            // Hide the existing cable of the same mounting task if present
            if (mountedCablesMap.TryGetValue(CurrentMountingTask, out Mountable oldMountable))
            {
                oldMountable.gameObject.SetActive(false);
            }

            previewingMountable = newMountable;
            newMountable.gameObject.SetActive(true);
        }

        private void SetMountedCablesState(bool isMounted)
        {
            foreach (var kvp in mountedCablesMap)
            {
                Mountable mountedCable = kvp.Value;
                mountedCable.gameObject.SetActive(isMounted);
            }
        }

        private void FinalizeMountingCable()
        {
            mountedCablesMap[CurrentMountingTask] = previewingMountable;
            CurrentMountingTask.SelectedMountable = previewingMountable;
            mountingFinalized?.Invoke();
            SetMountedCablesState(isMounted: true);
        }
        
    #if UNITY_EDITOR
        /// <summary>
        /// Invoked by <see cref="TaskSkipper.PlaceCable"/>
        /// </summary>
        /// <param name="selectedMountable"></param>
        public void DebugPlaceCableWithoutConfirmation(Mountable selectedMountable)
        {
            previewingMountable = selectedMountable;
            mountedCablesMap[CurrentMountingTask] = previewingMountable;
            previewingMountable.gameObject.SetActive(true);
        }
    #endif
    }
}
