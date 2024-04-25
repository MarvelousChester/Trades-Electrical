using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class EquipmentMounter : MonoBehaviour
    {
        [SerializeField] private EquipmentFactory factory;
        private const float MaxRaycastDistance = 5f;
        private MountPoint currentMountPoint = null;

        private void Update()
        {
            const int LeftMouseButton = 0;
            if (Input.GetMouseButtonDown(LeftMouseButton))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, MaxRaycastDistance))
                {
                    currentMountPoint = hit.transform.GetComponent<MountPoint>();
                }
            }
            else if (Input.GetMouseButtonUp(LeftMouseButton))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, MaxRaycastDistance))
                {
                    // TODO: Automate this using currently selected box
                    Mount(ItemType.DeviceBox, hit.collider, hit.transform);
                }
            }
        }

        private void Mount(ItemType mountableType, Collider destCollider, Transform destTransform)
        {
            if (!destTransform.TryGetComponent(out MountPoint mountPoint) ||
                mountPoint != currentMountPoint ||
                mountPoint.MountedItem != ItemType.None)
            {
                return;
            }

            Vector3 colliderHalfSize = destCollider.bounds.size / 2;
            Vector3 offsetSide = Vector3.Scale(colliderHalfSize, -destTransform.right);
            Vector3 offsetFront = Vector3.Scale(colliderHalfSize, destTransform.forward);

            if (mountPoint.MountingSides[mountableType] == MountingSide.Left)
            {
                offsetSide = -offsetSide;
            }

            GameObject mountable = factory.Spawn(mountableType);
            mountable.SetActive(true);
            mountable.transform.position = destTransform.position + offsetSide + offsetFront;
            mountable.transform.forward = destTransform.forward;

            if (mountPoint.MountingSides[mountableType] == MountingSide.Left)
            {
                mountable.transform.Rotate(0f, 0f, 180f);
            }

            mountPoint.MountedItem = mountableType;
            currentMountPoint = null;
        }
    }
}
