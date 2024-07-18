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

        /// <summary>
        /// Invoked by: <see cref="TaskHandler.previewCable"/>
        /// </summary>
        public void OnMountPreview(MountableName selectedMountable)
        {
            Mountable mountable = GetMountableFromMountableName(selectedMountable);

            if (mountable != null)
            {
                SwapPreviewingMountable(mountable);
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
            if (previewingMountable)
            {
                previewingMountable.gameObject.SetActive(false);
            }

            previewingMountable = newMountable;
            newMountable.gameObject.SetActive(true);
        }

        private void FinalizeMountingCable()
        {
            CurrentMountingTask.SelectedMountable = previewingMountable;
            mountingFinalized?.Invoke();
        }
    }
}
