using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class ItemCollection : MonoBehaviour
    {
        [SerializeField]
        private Mountable itemType;
        public Mountable ItemType { get => itemType; }

        public ItemLocation LocatedArea { get; private set; } = ItemLocation.Undefined;

        // Only use this in Editor scripts
        public ItemLocation LocatedAreaNonCached { get => GetComponentInParent<LocationMarker>().Location; }

        private Item[] childItems;
        public Item[] ChildItems { get => childItems; }

        private void Awake()
        {
            childItems = GetComponentsInChildren<Item>(includeInactive: true);
            LocatedArea = GetComponentInParent<LocationMarker>().Location;
        }

        private void Start()
        {
            EnableItems(false);
        }

        public void EnableItems(bool enable)
        {
            foreach (var item in childItems)
            {
                if (!item.IsMounted)
                {
                    item.gameObject.SetActive(enable);
                }
            }
        }
    }
}
