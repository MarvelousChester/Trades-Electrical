using System;
using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class ItemSelector : MonoBehaviour
    {
        public ItemCollection CurrentItemCollection { get; private set; } = null;
        public Action<ItemCollection> ItemSelected;
        public Action ToolbarClosed;

        private readonly Dictionary<ItemCollectionProperties, ItemCollection> itemCollectionMap = new();
        private ItemCollectionProperties previousCollectionProperties = ItemCollectionProperties.Undefined;
        private ItemCollectionProperties currentProperties = ItemCollectionProperties.Undefined;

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

            Item[] items = FindObjectsByType<Item>(sortMode: FindObjectsSortMode.None,
                findObjectsInactive: FindObjectsInactive.Include);
            foreach (Item item in items)
            {
                item.Mounted += () => CurrentItemCollection = null;
            }
        }

        public void OnItemToolbarButtonClick(Mountable selectedMountable)
        {
            // TODO: Set currentArea by determining the current player/camera position.
            // Delete this once we have a method to get current area. Added this for debugging purposes.
            ItemLocation currentLocation = ItemLocation.Bathroom;

            currentProperties = new(selectedMountable, currentLocation);

            if (previousCollectionProperties != ItemCollectionProperties.Undefined &&
                previousCollectionProperties != currentProperties)
            {
                DisplayMountingOptions(false, itemCollectionMap[previousCollectionProperties]);
            }

            CurrentItemCollection = itemCollectionMap[currentProperties];
            DisplayMountingOptions(true, CurrentItemCollection);
            previousCollectionProperties = currentProperties;

            ItemSelected?.Invoke(CurrentItemCollection);
        }

        public void OnItemToolbarClose()
        {
            if (currentProperties != ItemCollectionProperties.Undefined &&
                previousCollectionProperties == currentProperties)
            {
                DisplayMountingOptions(false, itemCollectionMap[currentProperties]);
            }
            CurrentItemCollection = null;
            ToolbarClosed?.Invoke();
        }

        private void DisplayMountingOptions(bool display, ItemCollection itemCollection)
        {
            itemCollection.EnableItems(display);
        }
    }
}
