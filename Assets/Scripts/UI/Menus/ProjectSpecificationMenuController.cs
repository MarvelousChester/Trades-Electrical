using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    /// <summary>
    ///     Defines a controller for the ProjectSpecificationMenu
    /// </summary>
    /// <remarks>
    ///     It is likely that the CloseButtonPressed event can be moved into the 
    ///     parent MenuController class, in which case this entire class will be 
    ///     redundant and can be replaced by the base class
    /// </remarks>
    public class ProjectSpecificationMenuController : MenuController
    {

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
        }

        [Obsolete("Replace with Display() in the parent class")]
        public void DisplayMenu(bool display) => Display(display);
    }
}

