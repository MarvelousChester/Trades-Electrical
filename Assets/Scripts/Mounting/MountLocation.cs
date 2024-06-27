using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    [RequireComponent(typeof(BoxCollider))]
    public class MountLocation : MonoBehaviour
    {
        [field: SerializeField] public MountingSide DefaultMountingSide { get; private set; }
        [SerializeField] private MountingSetting[] mountingSideOverrides;
        [field:SerializeField] public CinemachineVirtualCamera CameraPosition { get; private set; }    

        public Mountable MountedItem { get; set; } = null;
        public Dictionary<MountableName, MountingSide> OverriddenSides { get; private set; } = new();
        public Collider LocationCollider { get; private set; } = null;
        public MeasurementMarkers Measurements { get; private set; } = null;
        public GameObject MarkerObj { get; private set; } = null;
        
         
        private void Awake()
        {
            LocationCollider = GetComponent<BoxCollider>();
            Measurements = GetComponent<MeasurementMarkers>();

            foreach (MountingSetting setting in mountingSideOverrides)
            {
                OverriddenSides.Add(setting.mountable, setting.side);
            }
        }

        public void Enable(bool enable)
        {
            gameObject.SetActive(enable);
        }

        public void DestroyMarker()
        {
            if (MarkerObj)
            {
                Destroy(MarkerObj);
            }
        }

        public void SpawnOptionMarker(GameObject markerRef, MountableName mountableName)
        {
            const float OffsetBoost = 0.08f;

            BoxCollider thisCollider = transform.GetComponent<BoxCollider>();
            Vector3 colliderHalfSize = thisCollider.bounds.size / 2;

            Vector3 offsetSide = Vector3.zero;
            Vector3 offsetFront = Vector3.Scale(colliderHalfSize, transform.forward);
            MountingSide mountingSide = OverriddenSides.ContainsKey(mountableName) ?
                OverriddenSides[mountableName] : DefaultMountingSide;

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

            MarkerObj = Instantiate(markerRef, transform, true);
            MarkerObj.name = "Location Marker";
            MarkerObj.SetActive(true);
            MarkerObj.transform.position = transform.position + offsetSide + offsetFront;
        }
    }
}
