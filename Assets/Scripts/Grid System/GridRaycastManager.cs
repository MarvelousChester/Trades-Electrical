using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GridRaycastManager : MonoBehaviour
{
    [SerializeField]
    private Camera sceneCamera;

    [SerializeField]
    private GameObject selectedGrid;

    [SerializeField]
    private Grid grid;

    private Vector3 lastPosition;

    [SerializeField]
    private LayerMask placementLayermask;

    private void Update()
    {
        selectedGrid.transform.position = grid.CellToWorld(grid.WorldToCell(GetSelectedMapPosition()));
    }

    public Vector3 GetSelectedMapPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = sceneCamera.nearClipPlane;
        Ray ray = sceneCamera.ScreenPointToRay(mousePos);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100, placementLayermask))
        {
            lastPosition = hit.point;
        }
        return lastPosition;
    }
}
