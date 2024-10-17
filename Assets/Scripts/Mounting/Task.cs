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
        ConnectHomeRunToGangBox,
        [Description("Supply Cable to Outlet Box from Gang Box")]
        ConnectOutletBoxToGangBox,
        [Description("Supply Cable to Light Box from Gang Box")]
        ConnectLightBoxToGangBox,
        [Description("Terminate Light Box")]
        TerminateLightBox,
        [Description("Terminate Outlet Box")]
        TerminateOutletBox,
        [Description("Terminate Gang Box")]
        TerminateGangBox,
        [Description("Terminate Fan Box")]
        TerminateFanBox,
        [Description("Terminate Gang Bonds")]
        TerminateGangBonds,
        [Description("Terminate Gang Neutrals")]
        TerminateGangNeutrals,
        [Description("Terminate Gang Hots")]
        TerminateGangHots,

    }
}
