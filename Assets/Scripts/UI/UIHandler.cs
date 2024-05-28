using UnityEngine;
using UnityEngine.UIElements;
using VARLab.Navigation.PointClick;

namespace VARLab.TradesElectrical
{
    public class UIHandler : MonoBehaviour
    {
        [SerializeField] private PointClickNavigation navHandler;
        [SerializeField] private TaskHandler taskHandler;
        public UIBlocker Blocker { get; private set; }

        private void Awake()
        {
            Blocker = UIBlocker.Instance;
            Blocker.UiHandler = this;
        }

        public void EnableSceneInteraction(bool enable)
        {
            navHandler.EnableNavigation(enable);
            navHandler.EnableCameraPanAndZoom(enable);

        }

        public void OnMenuInitialize(VisualElement element)
        {
            Blocker.RegisterMouseEnterCallback(element);
            Blocker.RegisterMouseLeaveCallback(element);
        }
    }
}