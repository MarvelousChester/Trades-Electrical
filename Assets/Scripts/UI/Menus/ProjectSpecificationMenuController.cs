using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class ProjectSpecificationMenuController : MenuController
    {

        [FormerlySerializedAs("<MenuInitialized>k__BackingField")]
        public UnityEvent<VisualElement> Initialized = new();

        [FormerlySerializedAs("<CloseButtonPressed>k__BackingField")]
        public UnityEvent CloseButtonPressed = new();

        // Start is called in the parent class

        public override void Initialize()
        {
            // Close button events
            Button closeButton = Root.Q<Button>(UIHelper.CloseButtonId);

            closeButton.clicked += () =>
            {
                CloseButtonPressed?.Invoke();
                Debug.Log("Close button pressed");
                Display(false);
            };

            // Invoke the event to initialize the menu
            Initialized?.Invoke(Root);
        }

        [Obsolete("Replace with Display() in the parent class")]
        public void DisplayMenu(bool display) => Display(display);
    }
}

