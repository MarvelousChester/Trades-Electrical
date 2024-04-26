using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class EquipmentFactory : MonoBehaviour
    {
        [SerializeField] private GameObject deviceBox;
        [SerializeField] private GameObject twoGangBox;
        [SerializeField] private GameObject threeGangBox;
        [SerializeField] private GameObject fourGangBox;
        [SerializeField] private GameObject octagonalBox;
        [SerializeField] private GameObject squareBox;
        [SerializeField] private GameObject roundBox;
        [SerializeField] private GameObject fanBox;
        [SerializeField] private GameObject deviceBoxLowDepth;
        [SerializeField] private GameObject utilityBox;

        public GameObject Spawn(Mountable mountable)
        {
            return mountable switch
            {
                Mountable.DeviceBox => Instantiate(deviceBox),
                Mountable.TwoGangBox => Instantiate(twoGangBox),
                Mountable.ThreeGangBox => Instantiate(threeGangBox),
                Mountable.FourGangBox => Instantiate(fourGangBox),
                Mountable.OctagonalBox => Instantiate(octagonalBox),
                Mountable.SquareBox => Instantiate(squareBox),
                Mountable.RoundBox => Instantiate(roundBox),
                Mountable.FanBox => Instantiate(fanBox),
                Mountable.DeviceBoxLowDepth => Instantiate(deviceBoxLowDepth),
                Mountable.UtilityBox => Instantiate(utilityBox),
                _ => null,
            };
        }
    }
}
