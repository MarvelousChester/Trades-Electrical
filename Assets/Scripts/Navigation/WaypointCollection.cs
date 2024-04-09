using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class WaypointCollection : MonoBehaviour
    {
        [field: SerializeField]
        public ItemLocation LocatedArea { get; private set; } = ItemLocation.Undefined;
    }
}
