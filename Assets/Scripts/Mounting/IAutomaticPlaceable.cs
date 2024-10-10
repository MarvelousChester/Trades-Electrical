using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public interface IAutomaticPlaceable
    {
        public void AutomaticMountablePlace(MountingTask mountingTask);
    }
}
