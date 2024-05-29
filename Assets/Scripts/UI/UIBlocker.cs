using System;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    /// <summary>
    /// This is a normal C# class that is created and used as a singleton that acts as a "service" to register callbacks for UI elements to disable interactions with inspectables based on mouse hovering ui
    /// </summary>
    public class UIBlocker
    {
        public static UIBlocker Instance => instance.Value;
        public UIHandler UiHandler { get; set; }

        private static readonly Lazy<UIBlocker> instance = new Lazy<UIBlocker>(() => new UIBlocker());
        private bool withinUI;

        
        /// <summary>
        /// Callback to be called when the Mouse enters the panel.
        /// </summary>
        /// <param name="evt"></param>
        private void MouseEnterCallback(MouseEnterEvent evt, VisualElement elem)
        {
            // check if the target of the event is the background element (because UI events "bubble" through the UI tree, so it could be an event for a different element).
            if (evt.target == elem)
            {
                UnityEngine.Debug.Log("Enter Element");
                UiHandler.EnableSceneInteraction(false);
                withinUI = true;
            }
        }

        /// <summary>
        /// Callback to be called when the Mouse leaves the panel.
        /// </summary>
        /// <param name="evt"></param>
        private void MouseLeaveCallback(MouseLeaveEvent evt, VisualElement elem)
        {
            // check if the target of the event is the background element (because UI events "bubble" through the UI tree, so it could be an event for a different element).
            if (evt.target == elem)
            {
                UiHandler.EnableSceneInteraction(true);
                withinUI = false;
            }
        }

        /// <summary>
        /// Method that registers the MouseEnterCallback on the MouseEnter UI event.
        /// </summary>
        public void RegisterMouseEnterCallback(VisualElement elem)
        {
            // Registers a callback on the MouseEnterEvent which will call MouseEnterCallback
            elem.RegisterCallback<MouseEnterEvent, VisualElement>(MouseEnterCallback, elem);
        }

        /// <summary>
        /// Method that registers the MouseLeaveCallback on the MouseLeave UI event.
        /// </summary>
        public void RegisterMouseLeaveCallback(VisualElement elem)
        {
            // Registers a callback on the MouseLeaveEvent which will call MouseLeaveCallback
            elem.RegisterCallback<MouseLeaveEvent, VisualElement>(MouseLeaveCallback, elem);
        }
    }
}
