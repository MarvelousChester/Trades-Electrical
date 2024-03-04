using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class ItemCollection : MonoBehaviour
    {
        [SerializeField]
        private ItemType itemType;
        public ItemType ItemType { get => itemType; }

        public ItemLocation LocatedArea { get; set; } = ItemLocation.Undefined;

        private Item[] childItems;
        public Item[] ChildItems { get => childItems; }

        private void Awake()
        {
            childItems = GetComponentsInChildren<Item>(includeInactive: true);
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
