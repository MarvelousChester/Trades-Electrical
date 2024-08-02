using UnityEngine;

public enum TerminateOption
{
    DoNothing,
    TuckNeatly,
    TerminateBondToScrew
}

namespace VARLab.TradesElectrical
{
    public class TerminateCableLocation : MonoBehaviour
    {
        // Make it similar to mountable Object 
        public TerminateWireAnchor wirePositionToMountWireOn;


        public void EnableOrb(bool enable)
        {
            gameObject.SetActive(enable);
        }

        public void SetTerminatedWireOn(bool status)
        {
            wirePositionToMountWireOn.gameObject.SetActive(status);
        }
    }
}