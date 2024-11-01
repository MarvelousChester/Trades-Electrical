using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class WireMountingTask : MountingTask
    {
        public TerminationOptionType RequestedOptionType { get; set; }

        public Dictionary<MountableName, TerminationOptionType> CorrectOptionsMap { get; private set; }
        public Dictionary<MountableName, InteractableWire> SelectedOptionsMap { get; private set; }
        
        [Header("Expected Selections")] 
        [SerializeField] private TerminationOptionType correctOptionBondWire;
        [SerializeField] private TerminationOptionType correctOptionNeutralWire;
        [SerializeField] private TerminationOptionType correctOptionHotWire;

        private void Awake()
        {
            CorrectOptionsMap = new Dictionary<MountableName, TerminationOptionType>()
            {
                { MountableName.BondWire, correctOptionBondWire },
                { MountableName.NeutralWire, correctOptionNeutralWire },
                { MountableName.HotWire, correctOptionHotWire }
            };
            
            SelectedOptionsMap = new Dictionary<MountableName, InteractableWire>()
            {
                { MountableName.BondWire, null},
                { MountableName.NeutralWire, null},
                { MountableName.HotWire, null}
            };
        }
    }
}
