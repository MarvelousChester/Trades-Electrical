using Cinemachine;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class MountingTask : MonoBehaviour
    {
        [field: SerializeField]
        public Task TaskName { get; private set; }

        public MountableName RequestedMountableName { get; set; }

        public Mountable SelectedMountable { get; set; }

        [field: SerializeField]
        public CinemachineVirtualCamera TaskPreviewCamera { get; private set; }
        
        [field: SerializeField]
        public Mountable PreviewingMountable { get; set; }
    }
}
