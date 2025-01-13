using System.ComponentModel;

namespace VARLab.TradesElectrical
{
    public enum Task
    {
        None = -1,

        [Description("Outlet Box")]
        MountOutletBox,
        [Description("Gang Box")]
        MountGangBox,
        [Description("Light Box")]
        MountLightBox,
        [Description("Fan Box")]
        MountFanBox,

        [Description("Supply Cable to Fan Box from Gang Box")]
        ConnectFanBoxToGangBox,
        [Description("Supply Cable to Gang Box from Panel")]
        ConnectGangBoxToPanel,
        [Description("Supply Cable to Outlet Box from Gang Box")]
        ConnectOutletBoxToGangBox,
        [Description("Supply Cable to Light Box from Gang Box")]
        ConnectLightBoxToGangBox,

        [Description("Terminate Light Box")]
        TerminateLightBox,
        [Description("Terminate Outlet Box")]
        TerminateOutletBox,
        [Description("Terminate Fan Box")]
        TerminateFanBox,
        [Description("Terminate Gang Box")]
        TerminateGangBox,
        [Description("Terminate Bonds in Gang Box")]
        TerminateGangBoxBonds,
        [Description("Terminate Neutrals in Gang Box")]
        TerminateGangBoxNeutrals,
        [Description("Terminate Hots in Gang Box")]
        TerminateGangBoxHots,

        InstallFan = 150,
        InstallLight,
        InstallOutlet,
        InstallLightSwitch,
        InstallFanSwitch,
        InstallBreaker,

        ConnectFan = 200,
        ConnectLight,
        ConnectOutlet,
        [Description("Connect Light Switch")]
        ConnectLightSwitch,
        [Description("Connect Fan Switch")]
        ConnectFanSwitch,
        ConnectBreaker,
    }
}
