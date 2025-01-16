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
        [Description("7-1/4\" x 7-1/2\" Exhaust Fan Box")]
        FanBox,
        [Description("3x2x1-1/2\" Device Box")]
        DeviceBoxLowDepth,
        [Description("1110 Utility Box")]
        UtilityBox,
        [Description("4 x 1-1/2\" Octagonal Box")]
        OctagonalBracketBox,
        Panel,

        [Description("Fan Box from Gang Box")]
        FanToGangA = 100,
        [Description("Fan Box from Gang Box")]
        FanToGangB,
        [Description("Fan Box from Gang Box")]
        FanToGangC,
        [Description("Gang Box from Panel")]
        GangToPanelA,
        [Description("Gang Box from Panel")]
        GangToPanelB,
        [Description("Gang Box from Panel")]
        GangToPanelC,
        [Description("Outlet Box from Gang Box")]
        OutletToGangA,
        [Description("Outlet Box from Gang Box")]
        OutletToGangB,
        [Description("Outlet Box from Gang Box")]
        OutletToGangC,
        [Description("Light Box from Gang Box")]
        LightToGangA,
        [Description("Light Box from Gang Box")]
        LightToGangB,
        [Description("Light Box from Gang Box")]
        LightToGangC,

        // The "descriptions" below will likely need to be updated at a later date for use in UI
        [Description("FanToGangASecured")]
        FanToGangASecured,
        [Description("FanToGangBSecured")]
        FanToGangBSecured,
        [Description("FanToGangCSecured")]
        FanToGangCSecured,
        [Description("GangToPanelASecured")]
        GangToPanelASecured,
        [Description("GangToPanelBSecured")]
        GangToPanelBSecured,
        [Description("GangToPanelCSecured")]
        GangToPanelCSecured,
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

        [Description("Bond Conductor")]
        BondWire = 200,
        [Description("Neutral Conductor")]
        NeutralWire,
        [Description("Hot Conductor")]
        HotWire,

        ExhaustFan14In = 250,
        VentilationFan20In,
        VentilationFan6In,
        FanSupply,

        PotLight = 260,
        FloodLight,
        WallSconce,
        FlushMountLED,
        PotLightSupply,
        FlushMountLEDSupply,
        WallSconceSupply,
        FloodlightSupply,

        OutletGFCI = 270,
        Outlet20A,
        OutletTR,
        OutletAFCI,
        OutletSupply,

        LightSwitchSinglePole = 280,
        LightSwitch3Way,
        LightSwitch4Way,
        LightSwitchTimer60Minute,
        LightSwitchSinglePoleSupply,
        LightSwitch3WaySupply,
        LightSwitchTimer60MinuteSupply,
        LightSwitch4WaySupply,

        FanSwitchSinglePole = 290,
        FanSwitch3Way,
        FanSwitch4Way,
        FanSwitchTimer60Minute,
        FanSwitchSinglePoleSupply,
        FanSwitch3WaySupply,
        FanSwitchTimer60MinuteSupply,
        FanSwitch4WaySupply,

        Breaker15A120V = 300,
        Breaker20A120V,
        BreakerAFCI15A120V,
        Breaker30A240V,
    }
}
