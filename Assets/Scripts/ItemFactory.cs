using UnityEngine;

namespace VARLab.DLX
{
    public class ItemFactory : MonoBehaviour
    {
        public enum ItemType
        {
            None = -1,
            GangBox,
            CeilingBox,
        }

        [SerializeField]
        private Transform gangBox;

        public Transform Item
        {
            get
            {
                if (itemType != ItemType.None)
                {
                    return GetItem(itemType);
                }

                return null;
            }
        }

        private ItemType itemType = ItemType.None;

        public void SetItemType(int type)
        {
            itemType = (ItemType)type;
        }

        public void SetItemType(ItemType type)
        {
            itemType = type;
        }

        private Transform GetItem(ItemType type)
        {
            return type switch
            {
                ItemType.GangBox => Instantiate(gangBox),
                _ => null,
            };
        }
    }
}
