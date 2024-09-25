using System.ComponentModel;

namespace VARLab.TradesElectrical
{
    /// <summary>
    ///     Enumerators describing all possible mountables in the sim
    /// </summary>
    /// <remarks>
    ///     The <see cref="DescriptionAttribute"/> is used to provide a 
    ///     "friendly" text description for each mountable
    /// </remarks>
    public enum MountableName
    {
        None = -1,
        [Description("3x2x3\" Device Box")]
        DeviceBox = 0,
        [Description("2-1/2\" 2-Gang Box")]
        TwoGangBox,
        [Description("2-1/2\" 3-Gang Box")]
        ThreeGangBox,
        [Description("2-1/2\" 4-Gang Box")]
        FourGangBox,
        [Description("4 x 1-1/2\" Octagonal Box")]
        OctagonalBox,
        [Description("4-11/16\" Square Box")]
        SquareBox,
        [Description("4 x 1/4\" Round Box")]
        RoundBox,
        [Description("9-1/4\" x 9-3/4\" Standard Exhaust Fan Box")]
        FanBox,
        [Description("3x2x1-1/2\" Device Box")]
        DeviceBoxLowDepth,
        [Description("1110 Utility Box")]
        UtilityBox,
        [Description("4 x 1-1/2\" Octagonal Box")]
        OctagonalBracketBox,
        [Description("FanToGangA")]
        FanToGangA = 100,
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
        [Description("Bond Wire")]
        BondWire = 200,
        [Description("Neutral Wire")]
        NeutralWire,
        [Description("Hot Wire")]
        HotWire,
    }
}
