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
        public CinemachineVirtualCamera LocationPreviewCamera { get; private set; }

        [Header("Expected Selections")]
        [SerializeField] private MountableType correctMountableType;
        [SerializeField] private MountLocation correctLocation;

        public Mountable SelectedMountable { get; set; } = null;
        public MountLocation SelectedLocation { get; set; } = null;
    }
}
