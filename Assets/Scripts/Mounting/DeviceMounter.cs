using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class DeviceMounter : Mounter, IReplaceable
    {
        [SerializeField] private EquipmentFactory factory;
        [SerializeField] private WireMounter wireMounter;

        private DeviceMountingTask currentDeviceTask;
        private MountableName requestedDeviceName;
        private GameObject interactingDeviceObj;
        private GameObject postConnectionDeviceObj;

        private void Start()
        {
            wireMounter.MountingFinalized.AddListener(ConductorConnectionCompleted);
        }

        public override void OnMountPreview(MountingTask mountingTask)
        {
            DeviceMountingTask deviceMountingTask = mountingTask as DeviceMountingTask;
            if (!deviceMountingTask)
            {
                Debug.LogError("Trying to preview an invalid device");
                return;
            }

            currentDeviceTask = deviceMountingTask;
            PrepareToPreview(deviceMountingTask);
        }

        public override void OnMountConfirm()
        {
            wireMounter.OnMountConfirm();
        }

        public override void OnMountRedo()
        {
            wireMounter.OnMountRedo();
        }

        public bool OnMountableReplace(MountingTask mountingTask)
        {
            throw new System.NotImplementedException();
        }

        private void ConductorConnectionCompleted(MountingTask wireMountingTask)
        {
            if (postConnectionDeviceObj)
            {
                // Hide currently interacting object
                interactingDeviceObj.SetActive(false);

                // Show the final installed device after connecting
                postConnectionDeviceObj.SetActive(true);
                MountLocation location = currentDeviceTask.InstalledLocation;
                location.gameObject.SetActive(true);
                location.PlaceMountable(postConnectionDeviceObj.transform, requestedDeviceName);
                location.gameObject.SetActive(false);
            }

            Reset();
        }

        private void Reset()
        {
            currentDeviceTask = null;
            requestedDeviceName = MountableName.None;
            interactingDeviceObj = null;
            postConnectionDeviceObj = null;
        }

        private void PrepareToPreview(DeviceMountingTask mountingTask)
        {
            var wireMountingTask = mountingTask.GetComponent<WireMountingTask>();
            if (!interactingDeviceObj)
            {
                PreviewDevice(mountingTask);

                wireMounter.FetchComponentsFromObject(interactingDeviceObj);
                wireMounter.PrepareToPreview(wireMountingTask);
            }
            else
            {
                wireMounter.ShowTerminationOptions(wireMountingTask);
            }
        }

        private void PreviewDevice(DeviceMountingTask mountingTask)
        {
            MountableName deviceName = mountingTask.RequestedDevice;
            MountLocation location = mountingTask.InteractionLocation;

            location.gameObject.SetActive(true);

            interactingDeviceObj = factory.Spawn(deviceName);
            Device device = interactingDeviceObj.GetComponentInChildren<Device>();
            if (device.PreConnectionMountable != MountableName.None)
            {
                // Spawn and place pre connection mountable instead. Keep the
                // original device hidden to use at the end.
                postConnectionDeviceObj = interactingDeviceObj;
                postConnectionDeviceObj.SetActive(false);
                postConnectionDeviceObj.name = $"{deviceName} - Post Connection";

                interactingDeviceObj = factory.Spawn(device.PreConnectionMountable);
            }

            interactingDeviceObj.name = $"{deviceName}";
            location.PlaceMountable(interactingDeviceObj.transform, deviceName);

            location.gameObject.SetActive(false);
        }
    }
}
