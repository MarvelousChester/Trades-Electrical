using UnityEngine;

namespace VARLab.DLX
{
    public class ItemFactory : MonoBehaviour
    {
        public enum ItemType
        {
            None = -1,
            GangBox,
        }

        public static ItemFactory Instance { get; private set; }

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

        [SerializeField]
        private Transform gangBox;

        private ItemType itemType = ItemType.None;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }

        public void SetItemType(ItemType type)
        {
            itemType = type;
        }

        private Transform GetItem(ItemType type)
        {
            return type switch
            {
                ItemType.GangBox => gangBox,
                _ => null,
            };
        }
    }
}
