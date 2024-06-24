using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class CableMountingTask : MountingTask
    {
        [field: SerializeField] public Mountable[] MountableOptions { get; private set; }
        [field: SerializeField, Header("Expected Selection")] public Mountable CorrectMountable { get; private set; }
    }
}