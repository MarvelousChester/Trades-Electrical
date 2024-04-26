using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class MountLocation : MonoBehaviour
    {
        [SerializeField] private MountProperties[] Mountables;

        public Mountable MountedItem { get; set; } = Mountable.None;
        public Dictionary<Mountable, MountingSide> MountingSides { get; private set; } = new();

        private void Awake()
        {
            foreach (MountProperties properties in Mountables)
            {
                MountingSides.Add(properties.mountable, properties.side);
            }
        }

        public void Display(bool display)
        {
            gameObject.SetActive(display);
        }
    }
}
