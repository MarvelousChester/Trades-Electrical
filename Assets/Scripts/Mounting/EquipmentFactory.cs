using System.Collections.Generic;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class EquipmentFactory : MonoBehaviour
    {
        [SerializeField] private GameObject[] mountablePrefabs;

        private readonly Dictionary<MountableName, GameObject> prefabMap = new();

        private void Start()
        {
            foreach (GameObject prefabInstance in mountablePrefabs)
            {
                Mountable mountable = prefabInstance.GetComponentInChildren<Mountable>();
                if (mountable == null)
                {
                    Debug.LogError($"{prefabInstance.name} is an invalid mountable prefab!");
                    continue;
                }
                prefabMap.Add(mountable.Name, prefabInstance);
            }
        }

        public GameObject Spawn(MountableName mountableName)
        {
            return Instantiate(prefabMap[mountableName]);
        }
    }
}
