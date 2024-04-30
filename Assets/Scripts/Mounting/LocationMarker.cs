using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class LocationMarker : MonoBehaviour
    {
        [SerializeField] private ItemLocation location;
        public ItemLocation Location { get => location; }
    }
}
