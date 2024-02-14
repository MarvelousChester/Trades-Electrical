using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace VARLab.DLX
{
    public class ComponentHandler : MonoBehaviour
    {
        public GameObject model;

        public Transform[] WorldPoints;

        public ItemPlacementHandlerV2.PlaceableComponents Component;

        public void PlaceObjects()
        {
            ItemPlacementHandlerV2.Singleton.ComponentSelected(Component);
        }
    }  
}
