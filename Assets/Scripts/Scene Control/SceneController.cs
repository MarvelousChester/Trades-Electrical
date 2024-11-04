using UnityEngine;
using UnityEngine.Serialization;

namespace VARLab.TradesElectrical
{
    public class SceneController : MonoBehaviour
    {
        [FormerlySerializedAs("HouseOriginal")]
        public GameObject HouseRoughIn;
        public GameObject HouseFinal;

        /// <summary>
        ///     Activates the Rough-In prefab to show the house with only studs
        /// </summary>
        /// <remarks>
        ///     The "Final" prefab is disabled
        /// </remarks>
        public void SetHouseRoughInActive()
        {
            HouseFinal.SetActive(false);
            HouseRoughIn.SetActive(true);
        }


        /// <summary>
        ///     Disables Rough-In and enables the "Final" prefab which shows the
        ///     studs covered in drywall
        /// </summary>
        public void SetHouseFinalActive()
        {
            HouseRoughIn.SetActive(false);
            HouseFinal.SetActive(true);
        }
    }
}
