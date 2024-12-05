using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class DeviceMounter : Mounter, IReplaceable
    {
        public UnityEvent<DeviceMountingTask> MountingFinalized = new();

        [SerializeField] private EquipmentFactory factory;
        [SerializeField] private WireMounter wireMounter;

        private DeviceMountingTask currentDeviceTask;
        private MountableName requestedDeviceName;
        private GameObject interactingDeviceObj;
        private GameObject postConnectionDeviceObj;

        private void Start()
        {
            wireMounter.DeviceWireConnectionFinalized.AddListener(ConductorConnectionCompleted);
        }

        public override void OnMountPreview(MountingTask mountingTask)
        {
            DeviceMountingTask deviceMountingTask = mountingTask as DeviceMountingTask;
            if (!deviceMountingTask)
            {
                Debug.LogError("Trying to preview an invalid device");
                return;
            }

            // A device has already been installed by this task
            if (!currentDeviceTask && deviceMountingTask.InstalledLocation.MountedItem)
            {
                OnMountableReplace(deviceMountingTask);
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

        public void OnMountableReplace(MountingTask mountingTask)
        {
            DeviceMountingTask deviceMountingTask = mountingTask as DeviceMountingTask;
            if (!deviceMountingTask)
            {
                Debug.LogError("Trying to replace an invalid device");
                return;
            }

            deviceMountingTask.InstalledLocation.gameObject.SetActive(true);
            deviceMountingTask.InstalledLocation.DestroyMountable();
            deviceMountingTask.InstalledLocation.gameObject.SetActive(false);

            wireMounter.ReleaseFetchedComponents(deviceMountingTask.InteractionLocation.MountedItem);
            deviceMountingTask.InteractionLocation.gameObject.SetActive(true);
            deviceMountingTask.InteractionLocation.DestroyMountable();
            deviceMountingTask.InteractionLocation.gameObject.SetActive(false);

            deviceMountingTask.ResetTask();
        }

        private void ConductorConnectionCompleted()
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

                currentDeviceTask.SelectedMountable = postConnectionDeviceObj.GetComponentInChildren<Device>();
                MountingFinalized?.Invoke(currentDeviceTask);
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
                device.PreConnectionMountableInstance = interactingDeviceObj.GetComponentInChildren<Mountable>();
            }

            interactingDeviceObj.name = $"{deviceName}";
            location.PlaceMountable(interactingDeviceObj.transform, deviceName);

            location.gameObject.SetActive(false);
        }
    }
}
