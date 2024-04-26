using System;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class EquipmentMounter : MonoBehaviour
    {
        [SerializeField] private EquipmentFactory factory;

        public Action<MountLocation> Mounted;
        public Mountable Mountable { get; private set; } = Mountable.None;

        private const float MaxRaycastDistance = 5f;
        private MountLocation currentMountLocation = null;

        private void Update()
        {
            const int LeftMouseButton = 0;
            if (Input.GetMouseButtonDown(LeftMouseButton))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, MaxRaycastDistance))
                {
                    currentMountLocation = null;
                    currentMountLocation = hit.transform.GetComponent<MountLocation>();
                }
            }
            else if (Input.GetMouseButtonUp(LeftMouseButton))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, MaxRaycastDistance))
                {
                    Mount(Mountable, hit.collider, hit.transform);
                }
            }
        }

        public void OnMountableSelection(Mountable selectedMountable)
        {
            Mountable = selectedMountable;
        }

        private void Mount(Mountable mountable, Collider destCollider, Transform destTransform)
        {
            if (!destTransform.TryGetComponent(out MountLocation destMountLocation) ||
                destMountLocation != currentMountLocation ||
                destMountLocation.MountedItem != Mountable.None)
            {
                return;
            }

            Vector3 colliderHalfSize = destCollider.bounds.size / 2;
            Vector3 offsetSide = Vector3.Scale(colliderHalfSize, -destTransform.right);
            Vector3 offsetFront = Vector3.Scale(colliderHalfSize, destTransform.forward);

            if (destMountLocation.MountingSides[mountable] == MountingSide.Left)
            {
                offsetSide = -offsetSide;
            }

            GameObject mountableObj = factory.Spawn(mountable);
            mountableObj.name = $"{mountable} - {destTransform.name}";
            mountableObj.SetActive(true);
            mountableObj.transform.position = destTransform.position + offsetSide + offsetFront;
            mountableObj.transform.forward = destTransform.forward;

            if (destMountLocation.MountingSides[mountable] == MountingSide.Left)
            {
                mountableObj.transform.Rotate(0f, 0f, 180f);
            }

            destMountLocation.MountedItem = mountable;
            destMountLocation.Display(false);
            Mounted?.Invoke(destMountLocation);
            currentMountLocation = null;
        }
    }
}
