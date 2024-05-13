using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class Mountable : MonoBehaviour
    {
        [field: SerializeField]
        public MountableType Type { get; private set; }
    }
}
