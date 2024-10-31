using System;
using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class GangBoxWireMountingTask : WireMountingTask
    {
        [Serializable]
        public class ConductorSelection
        {
            public MountableName Conductor;
            public TerminationOptionType TerminationOption;

            public ConductorSelection()
            {
                Conductor = MountableName.None;
                TerminationOption = TerminationOptionType.None;
            }

            public ConductorSelection(MountableName conductor)
            {
                Conductor = conductor;
                TerminationOption = TerminationOptionType.None;
            }

            public ConductorSelection(MountableName conductor, TerminationOptionType option)
            {
                Conductor = conductor;
                TerminationOption = option;
            }
        }

        // Key = Connected box, Value = Conductors and correct options
        public Dictionary<MountableName, ConductorSelection> GangBoxCorrectOptionsMap { get; private set; }

        // Key = Connected box, Value = Conductors and selected options
        public Dictionary<MountableName, ConductorSelection> GangBoxSelectedOptionsMap { get; private set; }

        public WireNut PreviewingWireNut;

        [Header("Expected Selections for Gang Box")] 
        [SerializeField] private ConductorSelection outletCorrect;
        [SerializeField] private ConductorSelection fanCorrect;
        [SerializeField] private ConductorSelection lightCorrect;
        [SerializeField] private ConductorSelection panelCorrect;

        private void Awake()
        {
            GangBoxCorrectOptionsMap = new Dictionary<MountableName, ConductorSelection>
            {
                { MountableName.DeviceBox, outletCorrect },
                { MountableName.FanBox, fanCorrect },
                { MountableName.OctagonalBracketBox, lightCorrect },
                { MountableName.Panel, panelCorrect },
            };

            GangBoxSelectedOptionsMap = new Dictionary<MountableName, ConductorSelection>
            {
                { MountableName.DeviceBox, new ConductorSelection(MountableName.DeviceBox) },
                { MountableName.FanBox, new ConductorSelection(MountableName.FanBox) },
                { MountableName.OctagonalBracketBox, new ConductorSelection(MountableName.OctagonalBracketBox) },
                { MountableName.Panel, new ConductorSelection(MountableName.Panel) },
            };
        }
    }
}
