using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    [RequireComponent(typeof(ItemCollection))]
    public class CameraConfigurations : MonoBehaviour
    {
        [field: SerializeField]
        public List<CameraConfigPerWP> CameraConfigList { get; private set; } = new();

        public HashSet<int> WaypointInstanceSet { get; } = new();

        private ItemCollection itemCollection;

        private void Awake()
        {
            itemCollection = GetComponent<ItemCollection>();
            RemoveInvalidElementsFromList();
        }

        private void Reset()
        {
            ClearDataContainers();
        }

        private void RemoveInvalidElementsFromList()
        {
            CameraConfigList.RemoveAll((config) => config.waypoint == null);

            if (CameraConfigList.Count > 0)
            {
                ItemLocation waypointLoc =
                    CameraConfigList[0].waypoint.GetComponentInParent<WaypointCollection>().LocatedArea;
                ItemLocation itemLoc = itemCollection.LocatedAreaNonCached;
                if (waypointLoc != itemLoc)
                {
                    ClearDataContainers();
                }
            }
        }

        private void ClearDataContainers()
        {
            CameraConfigList.Clear();
            WaypointInstanceSet.Clear();
        }
    }
}
