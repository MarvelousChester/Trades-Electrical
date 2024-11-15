using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class DeviceMounter : Mounter, IReplaceable
    {
        [SerializeField] private EquipmentFactory factory;

        private GameObject interactingDeviceObj;

        public void PrepareToPreview(DeviceMountingTask mountingTask)
        {
            PreviewDevice(mountingTask);
        }

        public override void OnMountPreview(MountingTask mountingTask)
        {
            DeviceMountingTask deviceMountingTask = mountingTask as DeviceMountingTask;
            if (!deviceMountingTask)
            {
                Debug.LogError("Trying to preview an invalid device");
                return;
            }
        }

        public override void OnMountConfirm()
        {
            throw new System.NotImplementedException();
        }

        public override void OnMountRedo()
        {
            throw new System.NotImplementedException();
        }

        public bool OnMountableReplace(MountingTask mountingTask)
        {
            throw new System.NotImplementedException();
        }

        private void PreviewDevice(DeviceMountingTask mountingTask)
        {
            MountableName deviceName = mountingTask.InteractingMountableName;
            MountLocation location = mountingTask.InteractionLocation;

            location.gameObject.SetActive(true);

            interactingDeviceObj = factory.Spawn(deviceName);
            interactingDeviceObj.name = $"{deviceName} - {location.name}";

            location.PlaceMountable(interactingDeviceObj.transform, deviceName);

            location.gameObject.SetActive(false);
        }
    }
}
