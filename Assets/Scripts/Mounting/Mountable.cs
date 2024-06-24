using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class Mountable : MonoBehaviour
    {
        [field: SerializeField] public MountableName Name { get; private set; } = MountableName.None;
    }
}
