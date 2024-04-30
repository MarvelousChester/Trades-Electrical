using System;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class EquipmentMounter : MonoBehaviour
    {
        [SerializeField] private EquipmentFactory factory;

        public Action<MountLocation, GameObject> Mounted;
        public Mountable Mountable { get; set; } = Mountable.None;

        private const string LocationMarkerTag = "LocationMarker";
        private const float MaxRaycastDistance = 5f;
        // This flag is used to avoid unintentional mouse clicks on location markers when panning
        private Transform currentMountLoc = null;

        private void Update()
        {
            const int LeftMouseButton = 0;
            if (Input.GetMouseButtonDown(LeftMouseButton))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, MaxRaycastDistance) &&
                    hit.transform.CompareTag(LocationMarkerTag))
                {
                    currentMountLoc = null;
                    currentMountLoc = hit.transform;
                }
            }
            else if (Input.GetMouseButtonUp(LeftMouseButton))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, MaxRaycastDistance) &&
                    hit.transform.CompareTag(LocationMarkerTag) &&
                    hit.transform == currentMountLoc)
                {
                    Transform parent = hit.transform.parent;
                    Collider parentCollider = parent.GetComponent<Collider>();
                    Mount(Mountable, parentCollider, parent);
                }

                currentMountLoc = null;
            }
        }

        private void Mount(Mountable mountable, Collider destCollider, Transform destTransform)
        {
            if (!destTransform.TryGetComponent(out MountLocation destMountLoc) ||
                destMountLoc.MountedItem != Mountable.None)
            {
                return;
            }

            MountingSide mountingSide = destMountLoc.OverriddenSides.ContainsKey(mountable) ?
                destMountLoc.OverriddenSides[mountable] : destMountLoc.DefaultMountingSide;

            Vector3 colliderHalfSize = destCollider.bounds.size / 2;
            Vector3 offsetSide = Vector3.Scale(colliderHalfSize, destTransform.right);
            Vector3 offsetFront = Vector3.Scale(colliderHalfSize, destTransform.forward);

            if (mountingSide == MountingSide.Left)
            {
                offsetSide = -offsetSide;
            }
            else if (mountingSide == MountingSide.Front)
            {
                offsetSide = Vector3.zero;
            }

            GameObject mountableObj = factory.Spawn(mountable);
            mountableObj.name = $"{mountable} - {destTransform.name}";
            mountableObj.SetActive(true);
            mountableObj.transform.position = destTransform.position + offsetSide + offsetFront;
            mountableObj.transform.forward = destTransform.forward;

            if (mountingSide == MountingSide.Left)
            {
                mountableObj.transform.Rotate(0f, 0f, 180f);
            }

            destMountLoc.MountedItem = mountable;
            destMountLoc.Enable(false);
            Mounted?.Invoke(destMountLoc, mountableObj);
            currentMountLoc = null;
        }
    }
}
