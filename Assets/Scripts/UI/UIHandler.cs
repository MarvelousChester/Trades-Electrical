using UnityEngine;
using VARLab.Navigation.PointClick;

namespace VARLab.TradesElectrical
{
    public class UIHandler : MonoBehaviour
    {
        [SerializeField] private PointClickNavigation navHandler;
        private Collider[] components;

        //Finding Objects with "Collider" component, this includes inactive objects as well.
        private void Start()
        {
            components = FindObjectsByType<Collider>(findObjectsInactive: FindObjectsInactive.Include, sortMode: FindObjectsSortMode.None);
        }

        //Disabling all colliders when UI is opened.
        public void DisableGameObjectInteraction()
        {
            foreach (Collider collider in components)
            {
                collider.GetComponent<Collider>().enabled = false;
            }
            navHandler.EnableNavigation(false);
            navHandler.EnableCameraPanAndZoom(false);
        }

        //Enabling all colliders when UI is closed.
        public void EnableGameObjectInteraction()
        {
            foreach (Collider collider in components)
            {
                collider.GetComponent<Collider>().enabled = true;
            }
            navHandler.EnableNavigation(true);
            navHandler.EnableCameraPanAndZoom(true);
        }
    }
}