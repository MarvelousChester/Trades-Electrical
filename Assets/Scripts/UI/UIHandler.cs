using UnityEngine;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class UIHandler : MonoBehaviour
    {
        [SerializeField] private CameraController cameraController;
        [SerializeField] private TaskHandler taskHandler;

        // TODO: Listen to UI-related events in TaskHandler and distribute them to UI controllers

        public UIBlocker Blocker { get; private set; }

        private void Awake()
        {
            Blocker = UIBlocker.Instance;
            Blocker.UiHandler = this;
        }

        public void EnableSceneInteraction(bool enable)
        {
            cameraController.cameraPOVHandler.EnableCameraPanAndZoom(enable);
        }

        /// <summary>
        /// Invoked by <see cref="ContractorFeedbackNotificationController.MenuInitialized"/>
        /// </summary>
        /// <param name="element">the root visual element of the menu initialized</param>
        public void OnMenuInitialize(VisualElement element)
        {
            Blocker.RegisterMouseEnterCallback(element);
            Blocker.RegisterMouseLeaveCallback(element);
        }
    }
}