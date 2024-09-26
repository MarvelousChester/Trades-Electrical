using UnityEngine;

namespace VARLab.TradesElectrical
{
    public enum TerminationOptionType
    {
        None,
        BentOut,
        TuckedNeat,
        TiedToBond,
        TwoHotInOne,
        FourInOneHot,
        FourInOneNeutral,
    }

    public class WireTerminationOption : MonoBehaviour
    {
        [field: SerializeField] public TerminationOptionType Option { get; private set; }
        [field: SerializeField] public Task TerminationTask { get; private set; }
    }
}
