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
        HomeRunToGangA,
        HomeRunToGangB,
        HomeRunToGangC,
        OutletToGangA,
        OutletToGangB,
        OutletToGangC
    }
}
