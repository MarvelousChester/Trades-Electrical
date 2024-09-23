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

        public CameraPOVHandler cameraPOVHandler { get; private set; }

        private CinemachineCameraPriorityManager camPriorityManager;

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
        public void PreviewedMounting(BoxMountingTask boxMountingTask)
        {
            var mountLocation = boxMountingTask.SelectedLocation;
            if (mountLocation.CameraPosition == null)
            {
                Debug.LogWarning($"{mountLocation.name} location has no given preview camera");
            }
            SwitchCamera(mountLocation.CameraPosition);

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

        public void SwitchCamera(CinemachineVirtualCamera camera)
        {
            camPriorityManager.ActivateCamera(camera);
        }

        public void SwitchDefaultCamera()
        {
            cameraPOVHandler.EnableRecenterCamera(false);
            SwitchCamera(DefaultCamera);
        }
    }
}