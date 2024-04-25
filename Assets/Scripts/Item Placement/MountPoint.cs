using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class MountPoint : MonoBehaviour
    {
        [SerializeField] private MountProperties[] Mountables;

        public ItemType MountedItem { get; set; } = ItemType.None;
        public Dictionary<ItemType, MountingSide> MountingSides { get; private set; } = new();

        private void Awake()
        {
            foreach (MountProperties properties in Mountables)
            {
                MountingSides.Add(properties.item, properties.side);
            }
        }
    }
}
