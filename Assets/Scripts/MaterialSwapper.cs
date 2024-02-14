using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VARLab.DLX
{
    public class MaterialSwapper : MonoBehaviour
    {

        public Material[] fadeMaterials;

        [HideInInspector]
        public bool isPlacingComponent;

        private void Start()
        {
            isPlacingComponent = true;
        }
        // Start is called before the first frame update
        private void OnMouseEnter()
        {
            if (isPlacingComponent)
            {
                GetComponent<Renderer>().material = fadeMaterials[1];
            }
        }
        private void OnMouseExit()
        {
            if (isPlacingComponent)
            {
                GetComponent<Renderer>().material = fadeMaterials[0];
            }
        }
    }
}
