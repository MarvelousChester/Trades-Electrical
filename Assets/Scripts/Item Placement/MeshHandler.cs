using System;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    [RequireComponent(typeof(Collider))]
    public class MeshHandler : MonoBehaviour
    {
        [SerializeField] private GameObject marker;
        public bool IsMounted { get; private set; } = false;

        private Item item;
        private MeshRenderer[] childMeshes;
        private BoxCollider thisCollider;

        private void Awake()
        {
            thisCollider = GetComponent<BoxCollider>();
            childMeshes = GetComponentsInChildren<MeshRenderer>(true);
            item = GetComponentInParent<Item>();
        }

        private void OnEnable()
        {
            DetectOverlappingItems();
            SetMeshVisibility(false);
        }

        private void OnDisable()
        {
            SetMeshVisibility(true);
        }

        private void OnMouseEnter()
        {
            if (IsMounted) { return; }
            SetMeshVisibility(true);
            marker.SetActive(false);
            item.DisplayMeasurementMarkers?.Invoke(GetComponentInParent<MeasurementMarkers>());
        }

        private void OnMouseExit()
        {
            if (IsMounted) { return; }
            SetMeshVisibility(false);
            marker.SetActive(true);
            item.HideMeasurementMarkers?.Invoke();
        }

        private void OnMouseDown()
        {
            if (IsMounted) { return; }
            IsMounted = true;
            item.ParentCollection.EnableItems(false); // Deactivate the rest
            item.AnimationHandler.TriggerAnim();
            item.HideMeasurementMarkers?.Invoke();
        }

        private void FixedUpdate()
        {
            DetectOverlappingItems();
        }

        private void DetectOverlappingItems()
        {
            if (IsMounted) { return; }

            const int BufferLength = 20;
            Collider[] neighbours = new Collider[BufferLength];
            Physics.OverlapBoxNonAlloc(transform.position, thisCollider.size / 2, neighbours);
            foreach (var collider in neighbours)
            {
                if (collider == null) { break; }

                if (collider.TryGetComponent(out LocationMarker currentLocation))
                {
                    if (item.ParentCollection.LocatedArea == ItemLocation.Undefined)
                    {
                        item.ParentCollection.LocatedArea = currentLocation.Location;
                    }
                    // No need to check overlaps with the area collider, go to the next iteration
                    continue;
                }

                // Ignore the marker collider
                if (collider.CompareTag("ItemMarker") || collider.CompareTag("Stud"))
                {
                    continue;
                }

                if (collider != thisCollider)
                {
                    Debug.Log("Overlap detected between: " + transform.parent.name + " and " +
                        collider.transform.parent.name);
                    transform.parent.gameObject.SetActive(false);
                }
            }

            const int StartingIndex = 0;
            Array.Clear(neighbours, StartingIndex, BufferLength);
        }

        public void SetMeshVisibility(bool visible)
        {
            foreach (MeshRenderer mesh in childMeshes)
            {
                mesh.enabled = visible;
            }
        }
    }
}
