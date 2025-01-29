using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class WireMountingTask : MountingTask
    {
        [field: SerializeField] public MountableName HostBoxName { get; private set; } = MountableName.None;

        [field: SerializeField, Tooltip("Override termination/connection sequence")]
        public MountableName[] OverriddenSequence { get; private set; }

        [field: Header("Overridden Conductor Names")] 
        [field: SerializeField] public MountableName OverriddenBondName { get; private set; } = MountableName.None;
        [field: SerializeField] public MountableName OverriddenNeutralName { get; private set; } = MountableName.None;
        [field: SerializeField] public MountableName OverriddenHotName { get; private set; } = MountableName.None;

        public TerminationOptionType RequestedOptionType { get; set; }
        public Mountable HostBoxInstance { get; set; }

        public Dictionary<MountableName, TerminationOptionType> CorrectOptionsMap { get; private set; }
        public Dictionary<MountableName, InteractableWire> SelectedInteractableWiresOptionsMap { get; private set; }

        public Dictionary<MountableName, WireTerminationOption> SelectedOrbOptions;
        
        public Dictionary<MountableName, WireTerminationOption> OptionsToDisable = new();
        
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
            
            SelectedInteractableWiresOptionsMap = new Dictionary<MountableName, InteractableWire>()
            {
                { MountableName.BondWire, null},
                { MountableName.NeutralWire, null},
                { MountableName.HotWire, null}
            };
            
            SelectedOrbOptions = new Dictionary<MountableName, WireTerminationOption>()
            {
                { MountableName.BondWire, null },
                { MountableName.NeutralWire, null },
                { MountableName.HotWire, null }
            };
        }

        /// <summary>
        /// Checks if the task is fully correct.
        /// </summary>
        public override bool IsCorrect()
        {
            bool isAllCorrect = false;
            foreach (var kvp in CorrectOptionsMap)
            {
                MountableName mountableName = kvp.Key;
                TerminationOptionType correctOption = kvp.Value;

                if (SelectedInteractableWiresOptionsMap.TryGetValue(mountableName, out InteractableWire wire))
                {
                    // Compare the TerminationOptionType with the Option property of InteractableWire
                    if (wire.Option == correctOption)
                    {
                        isAllCorrect = true;
                    }
                    else
                    {
                        isAllCorrect = false;
                        break;
                    }
                }
            }

            return isAllCorrect;

        }

        public MountableName GetOverridenName(MountableName overrideToRetrieve)
        {
            MountableName overriddenName = overrideToRetrieve switch
            {
                MountableName.BondWire => OverriddenBondName,
                MountableName.NeutralWire => OverriddenNeutralName,
                MountableName.HotWire => OverriddenHotName,
                _ => MountableName.None
            };
            return overriddenName;
        }
        
        public void ResetTask()
        {
            SelectedInteractableWiresOptionsMap = new Dictionary<MountableName, InteractableWire>()
            {
                { MountableName.BondWire, null},
                { MountableName.NeutralWire, null},
                { MountableName.HotWire, null}
            };

            SelectedOrbOptions = new Dictionary<MountableName, WireTerminationOption>()
            {
                { MountableName.BondWire, null },
                { MountableName.NeutralWire, null },
                { MountableName.HotWire, null }
            };

            HostBoxInstance = null;
            SelectedMountable = null;
            RequestedMountableName = MountableName.None;
            PreviewingMountable = null;
        }
    }
}
