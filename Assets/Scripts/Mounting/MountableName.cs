using System.ComponentModel;

namespace VARLab.TradesElectrical
{
    public enum MountableName
    {
        None = -1,
        [Description("Device box")]
        DeviceBox,
        [Description("2-gang box")]
        TwoGangBox,
        [Description("3-gang box")]
        ThreeGangBox,
        [Description("4-gang box")]
        FourGangBox,
        [Description("Octagonal box")]
        OctagonalBox,
        [Description("Square box")]
        SquareBox,
        [Description("Round box")]
        RoundBox,
        [Description("Fan Box")]
        FanBox,
        [Description("Device box low-depth")]
        DeviceBoxLowDepth,
        [Description("Utility box")]
        UtilityBox,
        [Description("Octagonal Bracket box")]
        OctagonalBracketBox,
        [Description("FanToGangA")]
        FanToGangA,
        [Description("FanToGangB")]
        FanToGangB,
        [Description("FanToGangC")]
        FanToGangC,
        [Description("HomeRunToGangA")]
        HomeRunToGangA,
        [Description("HomeRunToGangB")]
        HomeRunToGangB,
        [Description("HomeRunToGangC")]
        HomeRunToGangC,
        [Description("OutletToGangA")]
        OutletToGangA,
        [Description("OutletToGangB")]
        OutletToGangB,
        [Description("OutletToGangC")]
        OutletToGangC,
        [Description("LightToGangA")]
        LightToGangA,
        [Description("LightToGangB")]
        LightToGangB,
        [Description("LightToGangC")]
        LightToGangC,
        [Description("FanToGangASecured")]
        FanToGangASecured,
        [Description("FanToGangBSecured")]
        FanToGangBSecured,
        [Description("FanToGangCSecured")]
        FanToGangCSecured,
        [Description("HomeRunToGangASecured")]
        HomeRunToGangASecured,
        [Description("HomeRunToGangBSecured")]
        HomeRunToGangBSecured,
        [Description("HomeRunToGangCSecured")]
        HomeRunToGangCSecured,
        [Description("OutletToGangASecured")]
        OutletToGangASecured,
        [Description("OutletToGangBSecured")]
        OutletToGangBSecured,
        [Description("OutletToGangCSecured")]
        OutletToGangCSecured,
        [Description("LightToGangASecured")]
        LightToGangASecured,
        [Description("LightToGangBSecured")]
        LightToGangBSecured,
        [Description("LightToGangCSecured")]
        LightToGangCSecured,
    }
}
