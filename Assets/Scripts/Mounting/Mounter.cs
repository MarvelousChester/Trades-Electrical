using UnityEngine;

namespace VARLab.TradesElectrical
{
    public abstract class Mounter : MonoBehaviour
    {
        public abstract void OnMountPreview(MountingTask mountingTask);
        public abstract void OnMountConfirm();
        public abstract void OnMountRedo();
    }
}
