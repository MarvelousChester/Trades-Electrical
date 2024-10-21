using System;
using System.Collections.Generic;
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

        private void Start()
        {
            // Removes need of using intialized menu for all UI elements 
            InitializeMenusWithUIBlocker();
        }

        public void EnableSceneInteraction(bool enable)
        {
            cameraController.cameraPOVHandler.EnableCameraPanAndZoom(enable);
        }

        /// <summary>
        /// Creates Mount Enter and Leave Callbacks to block click through the UI and Panning through them
        /// </summary>
        private void InitializeMenusWithUIBlocker()
        {
            UIDocument[] uiDocuments =  this.GetComponentsInChildren<UIDocument>();
            foreach (var document in uiDocuments)
            {
                SetUpBlockerForUI(document.rootVisualElement);
            }
        }

        public void SetUpBlockerForUI(VisualElement element)
        {
            Blocker.RegisterMouseEnterCallback(element);
            Blocker.RegisterMouseLeaveCallback(element);
        }
    }
}