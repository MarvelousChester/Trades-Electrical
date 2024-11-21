using Cinemachine;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public abstract class MountingTask : MonoBehaviour
    {
        [field: SerializeField] public Task TaskName { get; private set; } = Task.None;

        public virtual MountableName RequestedMountableName { get; set; } = MountableName.None;

        public Mountable SelectedMountable { get; set; }

        [field: SerializeField]
        public CinemachineVirtualCamera TaskPreviewCamera { get; private set; }

        public Mountable PreviewingMountable { get; set; }

        public abstract bool IsCorrect();



    }
}
