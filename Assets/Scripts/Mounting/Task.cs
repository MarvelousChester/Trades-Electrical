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
        [Description("Fan Box & Gang Box")]
        ConnectFanBoxToGangBox,
        [Description("Home Run & Gang Box")]
        ConnectHomeRunToGangBox,
        [Description("Outlet Box & Gang Box")]
        ConnectOutletBoxToGangBox,
        [Description("Light Box & Gang Box")]
        ConnectLightBoxToGangBox,
        [Description("Terminate Light Box")]
        TerminateLightBox,
        [Description("Terminate Outlet Box")]
        TerminateOutletBox,
        [Description("Terminate Gang Box")]
        TerminateGangBox,
        [Description("Terminate Fan Box")]
        TerminateFanBox,
    }
}
