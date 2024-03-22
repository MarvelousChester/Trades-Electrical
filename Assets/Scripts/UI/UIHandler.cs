using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class UIHandler : MonoBehaviour
    {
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
        }

        //Enabling all colliders when UI is closed.
        public void EnableGameObjectInteraction()
        {
            foreach (Collider collider in components)
            {
                collider.GetComponent<Collider>().enabled = true;
            }
        }
    }
}