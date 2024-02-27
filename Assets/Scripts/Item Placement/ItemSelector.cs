using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class ItemSelector : MonoBehaviour
    {
        private readonly Dictionary<ItemCollectionProperties, ItemCollection> itemCollectionMap = new();

        private void Start()
        {
            ItemCollection[] itemCollections = FindObjectsByType<ItemCollection>(
                sortMode: FindObjectsSortMode.None,
                findObjectsInactive: FindObjectsInactive.Include);

            foreach (ItemCollection collection in itemCollections)
            {
                ItemCollectionProperties properties = new(collection.ItemType, collection.LocatedArea);
                itemCollectionMap.Add(properties, collection);
            }
        }

        public void OnItemToolbarButtonClick(int selectedType)
        {
            // TODO: Set currentArea by determining the current player/camera position.
            // Delete this once we have a method to get current area. Added this for debugging purposes.
            ItemLocation currentLocation = ItemLocation.Bathroom;

            ItemCollectionProperties properties = new((ItemType)selectedType, currentLocation);
            DisplayItems(true, properties);
        }

        private void DisplayItems(bool display, ItemCollectionProperties collectionProperties)
        {
            itemCollectionMap[collectionProperties].EnableItems(display);
        }
    }
}
