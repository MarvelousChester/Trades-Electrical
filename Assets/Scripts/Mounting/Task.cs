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
        [Description("Supply Cable Mounting")]
        ConnectFanBoxToGangBox,
        ConnectHomeRunToGangBox,
    }
}
