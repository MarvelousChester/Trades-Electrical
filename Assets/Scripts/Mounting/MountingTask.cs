using Cinemachine;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class MountingTask : MonoBehaviour
    {
        [field: SerializeField]
        public Task UserTask { get; private set; }

        [field: SerializeField]
        public MountLocation[] LocationOptions { get; private set; }

        [field: SerializeField] 
        public MountableType[] MountableOptions { get; private set; }

        [field: SerializeField]
        public CinemachineVirtualCamera LocationPreviewCamera { get; private set; }

        [field: SerializeField, Header("Expected Selections")]
        public MountableType CorrectMountableType { get; private set; }

        [field: SerializeField] public MountLocation CorrectLocation { get; private set; }

        public Mountable SelectedMountable { get; set; } = null;
        public MountLocation SelectedLocation { get; set; } = null;
    }
}
