using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VARLab.DLX;

public class ItemPlacementHandlerV2 : MonoBehaviour
{
    [SerializeField]
    ComponentHandler[] componentHandlers;

    List<GameObject> selectedComponentChoices;

    [Serializable]
    public enum PlaceableComponents
    {
        GangBox,
        CeilingBox,
    }

    public static ItemPlacementHandlerV2 Singleton;

    private void Start()
    {
        Singleton = this;
        selectedComponentChoices = new List<GameObject>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            CheckRaycast();
        }
    }

    void CheckRaycast()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitPoint;

        if (Physics.Raycast(ray, out hitPoint))
        {
            if (hitPoint.collider.tag == "Component")
            {
                foreach (GameObject obj in selectedComponentChoices)
                {
                    if (obj == hitPoint.collider.gameObject)
                    {
                        obj.GetComponent<MaterialSwapper>().isPlacingComponent = false;
                        obj.GetComponent<AnimationHandler>().TriggerAnim();
                    }
                    else
                    {
                        Destroy(obj);
                    }
                }
                selectedComponentChoices.Clear();
            }

        }
    }

    public void ComponentSelected(PlaceableComponents component)
    {
        foreach (Transform spawnPoints in componentHandlers[((int)component)].WorldPoints)
        {
           GameObject tempGameObject =  Instantiate(componentHandlers[((int)component)].model, spawnPoints.position, spawnPoints.rotation);
            selectedComponentChoices.Add(tempGameObject);
        }
    }

    public void TempCall()
    {
        ComponentSelected(PlaceableComponents.GangBox);
    }
}
