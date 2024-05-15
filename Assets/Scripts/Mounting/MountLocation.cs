using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    [RequireComponent(typeof(BoxCollider))]
    public class MountLocation : MonoBehaviour
    {
        [field: SerializeField] public MountingSide DefaultMountingSide { get; private set; }
        [SerializeField] private MountProperties[] mountingSideOverrides;

        public Mountable MountedItem { get; set; } = null;
        public Dictionary<MountableType, MountingSide> OverriddenSides { get; private set; } = new();
        public Collider LocationCollider { get; private set; } = null;
        public MeasurementMarkers Measurements { get; private set; } = null;

        private GameObject markerObj = null;

        private void Awake()
        {
            LocationCollider = GetComponent<BoxCollider>();
            Measurements = GetComponent<MeasurementMarkers>();

            foreach (MountProperties properties in mountingSideOverrides)
            {
                OverriddenSides.Add(properties.mountable, properties.side);
            }
        }

        public void Enable(bool enable)
        {
            gameObject.SetActive(enable);
        }

        public void DestroyMarker()
        {
            if (markerObj)
            {
                Destroy(markerObj);
            }
        }

        public void SpawnOptionMarker(GameObject markerRef, MountableType selectedMountableType)
        {
            const float OffsetBoost = 0.08f;

            BoxCollider thisCollider = transform.GetComponent<BoxCollider>();
            Vector3 colliderHalfSize = thisCollider.bounds.size / 2;

            Vector3 offsetSide = Vector3.zero;
            Vector3 offsetFront = Vector3.Scale(colliderHalfSize, transform.forward);
            MountingSide mountingSide = OverriddenSides.ContainsKey(selectedMountableType) ?
                OverriddenSides[selectedMountableType] : DefaultMountingSide;

            switch (mountingSide)
            {
                case MountingSide.Left:
                    offsetSide = Vector3.Scale(colliderHalfSize, -transform.right);
                    offsetSide += (-transform.right * OffsetBoost);
                    break;
                case MountingSide.Right:
                    offsetSide = Vector3.Scale(colliderHalfSize, transform.right);
                    offsetSide += (transform.right * OffsetBoost);
                    break;
                case MountingSide.Front:
                    offsetFront += (transform.forward * OffsetBoost);
                    break;
            }

            markerObj = Instantiate(markerRef);
            markerObj.name = "Location Marker";
            markerObj.transform.parent = transform;
            markerObj.SetActive(true);
            markerObj.transform.position = transform.position + offsetSide + offsetFront;
        }
    }
}
