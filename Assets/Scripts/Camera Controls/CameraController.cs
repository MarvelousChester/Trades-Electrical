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

        [Tooltip("Time in seconds for camera to fade to black for transitions")]
        public float CameraFadeTime = 3f;

        private CinemachineCameraPriorityManager camPriorityManager;

        private CinemachineFade fade;

        private CinemachineBrain cinemachineBrain;

        public CameraPovHandler CameraPovHandler { get; private set; }

        private void Awake()
        {
            camPriorityManager = Camera.main.GetComponent<CinemachineCameraPriorityManager>();
            CameraPovHandler = gameObject.GetComponent<CameraPovHandler>();
            fade = Camera.main.GetComponent<CinemachineFade>();
            cinemachineBrain = Camera.main.GetComponent<CinemachineBrain>();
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

        public void PreviewedPanelBox(DeviceMountingTask installTask)
        { 
            StartCoroutine(CameraFadeTransitionCoroutine(installTask.TaskPreviewCamera));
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

        public void SwitchDefaultCameraWithFade()
        {
            StartCoroutine(CameraFadeTransitionCoroutine(DefaultCamera));
        }

        private void LookAtWithLock(Transform target)
        {
            CameraPovHandler.SetPovCamRecenterVector(target.position, DefaultCamera.transform.position);
            CameraPovHandler.EnableRecenterCamera(true);
        }

        /// <summary>
        ///     Performs a camera fade transition where the screen fades to black, the camera
        ///     is instantly changed, and then the screen fades back to normal at the new camera position.
        ///     
        ///     This allows for smooth camera transitions between disconnected areas in the scene
        /// </summary>
        /// <param name="installTask"></param>
        /// <returns></returns>
        private IEnumerator CameraFadeTransitionCoroutine(CinemachineVirtualCamera camera)
        {
            // Fade out and wait
            FadeOutTrigger(CameraFadeTime);
            yield return new WaitForSeconds(CameraFadeTime);

            // Change active camera. Expecting that the provided camera has a
            SwitchCamera(camera);

            // Fade back in
            FadeInTrigger(CameraFadeTime);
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
        
        public void FadeInTrigger(float time)
        {
            fade.FadeIn(time);
        }
        
        public void FadeOutTrigger(float time)
        {
            fade.FadeOut(time);
        }
        
    }
}