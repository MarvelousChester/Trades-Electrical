using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace VARLab.TradesElectrical
{
    
    public class WireSubTask : MonoBehaviour
    {
        [field: SerializeField] public WireOptions Type { get;  set; }
        
        [FormerlySerializedAs("orbOptions")] [field: SerializeField] public List<TerminateCableLocation> OrbOptions = new();

        [field: SerializeField] public TerminateCableLocation CorrectOrb;

        public TerminateWireAnchor WireAnchoredTo { get; set; }
        
        public TerminateCableLocation SelectedOrb { get; set; }

        public TerminateTaskStatus Status { get; set; }
        
    }
}