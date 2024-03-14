using System;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    [RequireComponent(typeof(AnimationHandler))]
    [RequireComponent(typeof(Collider))]
    public class Item : MonoBehaviour
    {
        [SerializeField] private GameObject marker;

        [SerializeField] MeasurementSystem measurementSystem;

        public Action<Item> Confirming;

        public bool IsMounted { get; private set; } = false;

        private ItemCollection parentCollection;
        private MeshRenderer mesh;

        private void Awake()
        {
            parentCollection = GetComponentInParent<ItemCollection>(true);
            mesh = GetComponent<MeshRenderer>();
            measurementSystem = GetComponent<MeasurementSystem>();
        }

        private void OnEnable()
        {
            DetectOverlappingItems();
            mesh.enabled = false;
        }

        private void OnDisable()
        {
            mesh.enabled = true;
        }

        private void OnMouseEnter()
        {
            if (IsMounted) { return; }
            mesh.enabled = true;
            marker.SetActive(false);
        }

        private void OnMouseExit()
        {
            if (IsMounted) { return; }
            UndoPlacement();
        }

        private void OnMouseUp()
        {
            if (IsMounted) { return; }
            Confirming?.Invoke(this);
            IsMounted = true;
            parentCollection.EnableItems(false); // Deactivate the rest
            measurementSystem.DisplayMeasurements(true);
        }

        public void ConfirmPlacement()
        {
            GetComponent<AnimationHandler>().TriggerAnim();
            measurementSystem.DisplayMeasurements(false);
            marker.SetActive(false);
        }

        public void UndoPlacement()
        {
            IsMounted = false;
            mesh.enabled = false;
            marker.SetActive(true);
            parentCollection.EnableItems(true);
            measurementSystem.DisplayMeasurements(false);
        }

        private void DetectOverlappingItems()
        {
            var thisCollider = GetComponent<BoxCollider>();

            const int BufferLength = 4;
            Collider[] neighbours = new Collider[BufferLength];
            Physics.OverlapBoxNonAlloc(transform.position, thisCollider.size / 2, neighbours);
            foreach (var collider in neighbours)
            {
                if (collider == null) { break; }

                if (collider.TryGetComponent(out LocationMarker currentLocation))
                {
                    if (parentCollection.LocatedArea == ItemLocation.Undefined)
                    {
                        parentCollection.LocatedArea = currentLocation.Location;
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
                    Debug.Log("Overlap detected between: " + name + " and " + collider.name);
                    gameObject.SetActive(false);
                }
            }

            const int StartingIndex = 0;
            Array.Clear(neighbours, StartingIndex, BufferLength);
        }
    }
}
