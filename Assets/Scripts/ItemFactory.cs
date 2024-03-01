using UnityEditor;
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

        public Transform Item
        {
            get
            {
                // Commented because WebGL build is failing due to the usage of AssetDatabase
                //return LoadPrefabItem(itemType);
                return new GameObject().transform;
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

        // Commented because WebGL build is failing due to the usage of AssetDatabase
        // The whole ItemFactory class will be deleted in the futute.
        //private Transform LoadPrefabItem(ItemType type)
        //{
        //    const string TwoGangBoxPath = "Assets/Prefab/Equipment/2GangBox.prefab";

        //    string prefabAssetPath = type switch
        //    {
        //        ItemType.GangBox => TwoGangBoxPath,
        //        _ => "",
        //    };

        //    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabAssetPath);
        //    if (prefab == null)
        //    {
        //        Debug.LogError($"Failed to load {prefabAssetPath}!");
        //        return null;
        //    }

        //    GameObject prefabInstance = Instantiate(prefab);
        //    prefabInstance.name = prefab.name;

        //    return prefabInstance.transform;
        //}
    }
}
