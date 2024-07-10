using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class CableMounter : MonoBehaviour, IMounter
    {
        public CableMountingTask CurrentMountingTask { private get; set; }

        [SerializeField] private UnityEvent<CableMountingTask> previewingCableSelection = new();
        [SerializeField] private UnityEvent<Task> openCableRouteSelection = new();
        private Mountable previewingMountable;

        /// <summary>
        /// Invoked by: <see cref="TaskHandler.previewCable"/>
        /// </summary>
        public void OnMountPreview(MountableName selectedMountable)
        {
            // Sticking to the iterative method to find the mountable instead of using a data container like
            // a HashSet because the max number of cable selection options is going to be 3.
            foreach (Mountable mountable in CurrentMountingTask.MountableOptions)
            {
                if (mountable.Name == selectedMountable)
                {
                    previewingMountable = mountable;
                    mountable.gameObject.SetActive(true);
                    previewingCableSelection?.Invoke(CurrentMountingTask);
                    return;
                }
            }

            // TODO: Display the dialog to confirm mounting
        }

        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.PreviewConfirmButtonPressed"/>
        /// </summary>
        public void OnMountConfirm()
        {
            CurrentMountingTask.SelectedMountable = previewingMountable;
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
    }
}
