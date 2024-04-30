using System;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class Item : MonoBehaviour
    {
        [SerializeField] private MeshHandler meshHandler;
        public ItemCollection ParentCollection
        {
            get => GetComponentInParent<ItemCollection>(true);
        }
        public AnimationHandler AnimationHandler
        {
            get => GetComponent<AnimationHandler>();
        }
        public bool IsMounted { get => meshHandler.IsMounted; }

        public Action Mounted;
        public Action<MeasurementMarkers> DisplayMeasurementMarkers;
        public Action HideMeasurementMarkers;
    }
}
