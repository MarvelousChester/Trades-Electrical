using UnityEngine;

namespace VARLab.TradesElectrical
{
    public enum TerminationOptionType
    {
        // Common for all boxes
        None,
        BentOut,
        TuckedNeat,
        TiedToBond,
        // Options specific for Gang Box
        TiedToWireNutAlone = 20,
        TiedToWireNutWithOthers,
    }

    public class WireTerminationOption : MonoBehaviour
    {
        [field: SerializeField] public TerminationOptionType Option { get; private set; }
        [field: SerializeField] public Task TerminationTask { get; private set; }
    }
}
