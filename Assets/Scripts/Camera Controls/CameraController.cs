using Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using VARLab.CORECinema;

namespace VARLab.TradesElectrical
{
    public class CameraController : MonoBehaviour
    {

        [field: SerializeField] public CinemachineVirtualCamera DefaultCamera { get; private set; }

        [field: SerializeField] public UnityEvent PreviewingMountable { get; private set; } = new();

        private CinemachineCameraPriorityManager camPriorityManager;
        private bool isMountableEditing;

        public CameraPOVHandler cameraPOVHandler { get; private set; }
        
        private void Awake()
        {
            camPriorityManager = Camera.main.GetComponent<CinemachineCameraPriorityManager>();
            cameraPOVHandler = gameObject.GetComponent<CameraPOVHandler>();
        }
        
        /// <summary>
        /// Invoked by <see cref="WireMounter.Previewing"/>
        /// </summary>
        public void PreviewedMountingLocations(BoxMountingTask boxMountingTask)
        {
            if (boxMountingTask.TaskPreviewCamera == null)
                Debug.LogWarning($"{boxMountingTask.name} has no given location preview camera");
            SwitchCamera(boxMountingTask.TaskPreviewCamera);
        }

        /// <summary>
        ///     Invoked by <see cref="BoxMounter.previewMounting" />
        /// </summary>
        public void PreviewedMounting(MountingTask mountingTask, bool isEditing)
        {
            var mountLocation = ((BoxMountingTask)mountingTask).SelectedLocation;
            if (mountLocation.CameraPosition == null)
                Debug.LogWarning($"{mountLocation.name} location has no given preview camera");
            SwitchCamera(mountLocation.CameraPosition);
            if (!isEditing) PreviewingMountable?.Invoke();

            RecenterDefaultCameraToLastTask(mountLocation.transform.position);
        }

        /// <summary>
        ///     Invoked by <see cref="CableMounter.previewingCableSelection" />
        /// </summary>
        public void PreviewedCable(CableMountingTask mountingTask)
        {
            SwitchCamera(mountingTask.TaskPreviewCamera);
            RecenterDefaultCameraToLastTask(mountingTask.PreviewingMountable.gameObject.transform.position);
        }

        public void PreviewedTerminateBox(WireMountingTask terminateCableTask)
        {
            SwitchCamera(terminateCableTask.TaskPreviewCamera);
            // TODO Given transformation Might need to be adjusted
            RecenterDefaultCameraToLastTask(terminateCableTask.TaskPreviewCamera.transform.position);
        }

        private void RecenterDefaultCameraToLastTask(Vector3 lastTaskPosition)
        {
            cameraPOVHandler.SetPovCamRecenterVector(lastTaskPosition, DefaultCamera.transform.position);
            cameraPOVHandler.EnableRecenterCamera(true);
        }
        
        /// <summary>
        ///     Invoked by <see cref="EditMountedObject.hideEditDialog" />
        /// </summary>
        public void EditDialogClosed()
        {
            if (!isMountableEditing) SwitchDefaultCamera();
        }

        public void SwitchCamera(CinemachineVirtualCamera camera)
        {
            camPriorityManager.ActivateCamera(camera);
        }

        public void SwitchDefaultCamera()
        {
            cameraPOVHandler.EnableRecenterCamera(false);
            SwitchCamera(DefaultCamera);
        }

        public void MountableEdited()
        {
            isMountableEditing = true;
        }

        public void MountableEditedExit()
        {
            isMountableEditing = false;
        }
    }
}