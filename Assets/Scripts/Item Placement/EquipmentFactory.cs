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

        public GameObject Spawn(ItemType type)
        {
            return type switch
            {
                ItemType.DeviceBox => Instantiate(deviceBox),
                ItemType.TwoGangBox => Instantiate(twoGangBox),
                ItemType.ThreeGangBox => Instantiate(threeGangBox),
                ItemType.FourGangBox => Instantiate(fourGangBox),
                ItemType.OctagonalBox => Instantiate(octagonalBox),
                ItemType.SquareBox => Instantiate(squareBox),
                ItemType.RoundBox => Instantiate(roundBox),
                ItemType.FanBox => Instantiate(fanBox),
                ItemType.DeviceBoxLowDepth => Instantiate(deviceBoxLowDepth),
                ItemType.UtilityBox => Instantiate(utilityBox),
                _ => null,
            };
        }
    }
}
