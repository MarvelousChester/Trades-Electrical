using System.Collections;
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

        public CameraPovHandler CameraPovHandler { get; private set; }

        private void Awake()
        {
            camPriorityManager = Camera.main.GetComponent<CinemachineCameraPriorityManager>();
            CameraPovHandler = gameObject.GetComponent<CameraPovHandler>();
        }

        /// <summary>
        ///     Invoked by <see cref="WireMounter.Previewing" />
        /// </summary>
        public void PreviewedMountingLocations(BoxMountingTask boxMountingTask)
        {
            if (boxMountingTask.TaskPreviewCamera == null)
            {
                Debug.LogWarning($"{boxMountingTask.name} has no given location preview camera");
            }

            SwitchCamera(boxMountingTask.TaskPreviewCamera);
        }

        /// <summary>
        ///     Invoked by <see cref="BoxMounter.previewMounting" />
        /// </summary>
        public void PreviewedMounting(BoxMountingTask boxMountingTask)
        {
            MountLocation mountLocation = boxMountingTask.SelectedLocation;
            if (mountLocation.CameraPosition == null)
            {
                Debug.LogWarning($"{mountLocation.name} location has no given preview camera");
            }

            SwitchCamera(mountLocation.CameraPosition);

            LookAtWithLock(mountLocation.transform);
        }

        /// <summary>
        ///     Invoked by <see cref="CableMounter.previewingCableSelection" />
        /// </summary>
        public void PreviewedCable(CableMountingTask mountingTask)
        {
            SwitchCamera(mountingTask.TaskPreviewCamera);
            LookAtWithLock(mountingTask.PreviewingMountable.gameObject.transform);
        }

        public void PreviewedTerminateBox(WireMountingTask terminateCableTask)
        {
            SwitchCamera(terminateCableTask.TaskPreviewCamera);
            LookAtWithLock(terminateCableTask.TaskPreviewCamera.transform);
        }

        /// <summary>
        ///     Invoked by <see cref="BoxMounter.LookAtMountedObject" />
        /// </summary>
        public void LookAtWithoutLock(Transform target)
        {
            LookAtWithLock(target);
            StartCoroutine(nameof(WaitUntilRecenterFinalizes));
        }

        public void SwitchCamera(CinemachineVirtualCamera camera)
        {
            camPriorityManager.ActivateCamera(camera);
        }

        public void SwitchDefaultCamera()
        {
            CameraPovHandler.EnableRecenterCamera(false);
            SwitchCamera(DefaultCamera);
        }

        private void LookAtWithLock(Transform target)
        {
            CameraPovHandler.SetPovCamRecenterVector(target.position, DefaultCamera.transform.position);
            CameraPovHandler.EnableRecenterCamera(true);
        }

        /// <summary>
        ///     Coroutine that waits until the camera's rotation closely matches the follow target's rotation
        ///     (until recentering finalizes)
        /// </summary>
        /// <returns>An IEnumerator for coroutine control</returns>
        private IEnumerator WaitUntilRecenterFinalizes()
        {
            // Define a threshold angle to determine when the camera's rotation is sufficiently aligned
            const float threshold = 1.0f;

            // Wait until the camera's rotation closely matches the follow target's rotation
            yield return new WaitUntil(() =>
            {
                Quaternion followTargetRotation = DefaultCamera.Follow.transform.rotation;
                Quaternion mainCameraRotation = Camera.main.transform.rotation;

                // Calculate the angle difference to assess alignment
                float angle = Quaternion.Angle(followTargetRotation, mainCameraRotation);

                // Check if the angle difference is within an acceptable range, indicating stability
                return angle < threshold;
            });

            // Once aligned, disable the camera recentering to allow free look
            CameraPovHandler.EnableRecenterCamera(false);
        }
    }
}