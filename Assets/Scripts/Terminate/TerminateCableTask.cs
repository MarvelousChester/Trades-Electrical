using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public enum TerminateTaskStatus
    {
        FirstTime,
        Editing,
        Done
    }
    
    public class TerminateCableTask : MonoBehaviour
    {
        [field: SerializeField] public Task TaskName { get; private set; }

        [field: SerializeField] public WireSubTask[] Wires { get; private set; }
        [field: SerializeField] public CinemachineVirtualCamera TaskViewCamera { get; private set; }

        public WireSubTask SelectedWire { get; set; }
        public TerminateCableLocation OrbSelected { get; set; }
        public WireSubTask WireBeingPlaced  { get; set; }
        
        private readonly Dictionary<WireOptions, WireSubTask> currentPlacedWires = new();

        public TerminateTaskStatus Status { get; set; }  = TerminateTaskStatus.FirstTime;

        // Don't need wire param, just use the above selected wire
        public void EnableCurrnetWiresTerminateCableOptions(bool enable)
        {
            foreach (var orb in SelectedWire.OrbOptions)
            {
                orb.EnableOrb(enable);
            }
        }

        public void EnableTerminateFinalOption(TerminateCableLocation location)
        {
            
            SelectedWire.SelectedOrb = location;
            
            if(!currentPlacedWires.ContainsKey(WireBeingPlaced.Type))
            { 
                currentPlacedWires.Add(WireBeingPlaced.Type, WireBeingPlaced);
            }
            else
            {
                currentPlacedWires[SelectedWire.Type] = WireBeingPlaced;
            }
            location.SetTerminatedWireOn(true);
        }

        public void RemoveFinalizedWire(WireOptions type)
        {
            if (WireBeingPlaced != null)
            { 
                currentPlacedWires[type].WireAnchoredTo.gameObject.SetActive(false);
                currentPlacedWires[type].WireAnchoredTo = null;
                SelectedWire = currentPlacedWires[type];
                currentPlacedWires.Remove(type);
                
            }
        }
        
    }
}