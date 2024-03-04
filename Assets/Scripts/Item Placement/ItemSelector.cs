using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class ItemSelector : MonoBehaviour
    {
        private readonly Dictionary<ItemCollectionProperties, ItemCollection> itemCollectionMap = new();
        private ItemCollectionProperties previousCollectionProperties = ItemCollectionProperties.Undefined;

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

            ItemCollectionProperties currentProperties = new((ItemType)selectedType, currentLocation);

            if (previousCollectionProperties != ItemCollectionProperties.Undefined &&
                previousCollectionProperties != currentProperties)
            {
                DisplayMountingOptions(false, itemCollectionMap[previousCollectionProperties]);
            }

            DisplayMountingOptions(true, itemCollectionMap[currentProperties]);
            previousCollectionProperties = currentProperties;
        }

        private void DisplayMountingOptions(bool display, ItemCollection itemCollection)
        {
            itemCollection.EnableItems(display);
        }
    }
}
