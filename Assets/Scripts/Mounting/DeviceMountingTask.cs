using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class DeviceMountingTask : MountingTask
    {
        [field: SerializeField, Tooltip("Location to instantiate before connecting conductors")]
        public MountLocation InteractionLocation { get; private set; }

        [field: SerializeField, Tooltip("Location to instantiate after connecting conductors")]
        public MountLocation InstalledLocation { get; private set; }

        [HideInInspector] public MountableName InteractingMountableName;

        public override bool IsCorrect()
        {
            throw new System.NotImplementedException();
        }
    }
}
