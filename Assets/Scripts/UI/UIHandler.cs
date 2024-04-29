using UnityEngine;
using VARLab.Navigation.PointClick;

namespace VARLab.TradesElectrical
{
    public class UIHandler : MonoBehaviour
    {
        [SerializeField] private PointClickNavigation navHandler;

        public void EnableSceneInteraction(bool enable)
        {
            navHandler.EnableNavigation(enable);
            navHandler.EnableCameraPanAndZoom(enable);
        }
    }
}