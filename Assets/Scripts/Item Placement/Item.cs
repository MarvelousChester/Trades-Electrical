using System;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class Item : MonoBehaviour
    {
        public bool Attached { get; private set; } = false;

        private ItemCollection parentCollection;

        private void Awake()
        {
            parentCollection = GetComponentInParent<ItemCollection>(true);
        }

        private void OnEnable()
        {
            SetMaterialTransparent(true);
            DetectOverlappingItems();
        }

        private void OnMouseEnter()
        {
            if (Attached) { return; }
            SetMaterialTransparent(false);
        }

        private void OnMouseExit()
        {
            if (Attached) { return; }
            SetMaterialTransparent(true);
        }

        private void OnMouseUp()
        {
            if (Attached) { return; }

            Attached = true;
            SetMaterialTransparent(false);

            // Deactivate the rest
            foreach (Item item in parentCollection.ChildItems)
            {
                if (item != this && !item.Attached)
                {
                    item.gameObject.SetActive(false);
                }
            }
        }

        private void DetectOverlappingItems()
        {
            var thisCollider = GetComponent<BoxCollider>();

            const int BufferLength = 3;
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

                if (collider != thisCollider)
                {
                    Debug.Log("Overlap detected between: " + name + " and " + collider.name);
                    gameObject.SetActive(false);
                }
            }

            const int StartingIndex = 0;
            Array.Clear(neighbours, StartingIndex, BufferLength);
        }

        private void SetMaterialTransparent(bool transparent)
        {
            Material material = GetComponent<MeshRenderer>().material;
            material.SetFloat("_Surface", transparent ? 0 : 1);
            material.SetFloat("_Transparency_Intensity", transparent ? 0.5f : -0.1f);
            material.SetShaderPassEnabled("SHADOWCASTER", !transparent);
            material.renderQueue = transparent ? 3000 : 2000;
        }
    }
}
