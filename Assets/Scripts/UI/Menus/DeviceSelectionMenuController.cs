namespace VARLab.TradesElectrical
{
    public class DeviceSelectionMenuController : TabbedTaskMenuController
    {
        public override Task DefaultTab { get => TrackedDefaultTab; set => TrackedDefaultTab = value; }

        public override Task FallbackTab { get => TrackedFallbackTab; set => TrackedFallbackTab = value; }

        protected Task TrackedDefaultTab = Task.InstallFan;

        protected Task TrackedFallbackTab = Task.InstallFan;

        private const string InstallTaskHeaderPrefix = "Install ";
        private const string InstallTaskConfirmationPrefix = "Confirm selection for ";

        public override void Initialize()
        {
            base.Initialize();

            // Disable Outlet installation buttons
            SetTaskOptionEnabled(Task.InstallOutlet, MountableName.OutletGFCI, false);
            SetTaskOptionEnabled(Task.InstallOutlet, MountableName.Outlet20A, false);
            SetTaskOptionEnabled(Task.InstallOutlet, MountableName.OutletAFCI, false);
            SetTaskOptionEnabled(Task.InstallOutlet, MountableName.OutletTR, false);

            // Disable light switch installation buttons
            SetTaskOptionEnabled(Task.InstallLightSwitch, MountableName.Timer60Minute, false);
            SetTaskOptionEnabled(Task.InstallLightSwitch, MountableName.Switch4Way, false);
            SetTaskOptionEnabled(Task.InstallLightSwitch, MountableName.Switch3Way, false);

            // Disable fan switch installation buttons
            SetTaskOptionEnabled(Task.InstallFanSwitch, MountableName.Switch3Way, false);
            SetTaskOptionEnabled(Task.InstallFanSwitch, MountableName.Switch4Way, false);
            SetTaskOptionEnabled(Task.InstallFanSwitch, MountableName.Timer60Minute, false);
            SetTaskOptionEnabled(Task.InstallFanSwitch, MountableName.SwitchSinglePole, false);
        }

        public override ConfirmSelectionInfo GenerateSelectionInfo(MountableName mountable, Task task)
        {
            // The current implementation of the ConfirmSelectionMenuController will NOT work
            // with the addition of a third workflow (Installing Devices).
            // This is a PLACEHOLDER until that refactor is implemented.
            return new ConfirmSelectionInfo
            {
                MainLabelText = InstallTaskConfirmationPrefix + mountable.ToDescription(),
                SecondaryLabelText = InstallTaskHeaderPrefix + task.ToDescription(),
                IsPreviewing = false
            };
        }
    }
}