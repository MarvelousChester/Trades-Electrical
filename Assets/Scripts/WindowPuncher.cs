using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.ProBuilder.MeshOperations;

public class WindowPuncher : MonoBehaviour
{
    [SerializeField]
    public bool isWindow = true;

    [SerializeField]
    Transform[] cornerLocators;

    [SerializeField]
    GameObject[] collisionLocators;

    [SerializeField]
    Transform[] hitWallCornerLocators = new Transform[8];

    GameObject targetWallBuilder = null;

    public float waitTime;

    public float maxRayDistance;

    private Plane bottomOfWall;

    // Start is called before the first frame update
    void Start()
    {
        bottomOfWall = new();
        bottomOfWall.Set3Points(cornerLocators[0].transform.position, cornerLocators[4].transform.position, cornerLocators[1].transform.position);
        SeekIntersection();
        Debug.Log("Initializing...");
        StartCoroutine(WaitForTime());
    }

    //find all the intersections inside the window puncher object. Draw a new shape inside so long as all casts hit the exact same object
    public void SeekIntersection()
    {
        RaycastHit hit;
        bool missedRay = false;
        for (int i = 0; i < 4; i++)
        {
            if (Physics.Raycast(cornerLocators[i].transform.position, cornerLocators[i].forward, out hit, maxRayDistance) && targetWallBuilder == null && hit.collider.gameObject.GetComponent<FrameBuilder>() != null)
            {
                Debug.DrawRay(cornerLocators[i].transform.position, cornerLocators[1].transform.forward * hit.distance, Color.yellow);
                Debug.Log("Did Hit at" + hit.point);
                Debug.Log(hit.collider.gameObject.name);
                GameObject holdMe = new GameObject("collisionPoint" + i);
                holdMe.transform.position = hit.point;
                holdMe.transform.rotation = hit.transform.rotation;
        
                collisionLocators[i] = holdMe;
                targetWallBuilder = hit.collider.gameObject;
            }
            else if (Physics.Raycast(cornerLocators[i].transform.position, cornerLocators[i].forward, out hit, maxRayDistance) && targetWallBuilder == null && hit.collider.gameObject.GetComponent<FrameBuilder>() == null)
            {
                missedRay = true;
                Debug.Log("The primary bisecting object does not have the FRAMEBUILDER component. No portal will be placed.");
                break;
            }
            else if ((Physics.Raycast(cornerLocators[i].transform.position, cornerLocators[i].forward, out hit, maxRayDistance) && targetWallBuilder == hit.collider.gameObject))
            {
                Debug.DrawRay(cornerLocators[i].transform.position, cornerLocators[1].transform.forward * hit.distance, Color.yellow);
                Debug.Log("Did Hit at" + hit.point);
                Debug.Log(hit.collider.gameObject.name);
                GameObject holdMe = new GameObject("collisionPoint" + i);
                holdMe.transform.position = hit.point;
                holdMe.transform.rotation = hit.transform.rotation;
                collisionLocators[i] = holdMe;
            }
            else if ((Physics.Raycast(cornerLocators[i].transform.position, cornerLocators[i].forward, out hit, maxRayDistance) && targetWallBuilder != hit.collider.gameObject))
            {
                Debug.DrawRay(cornerLocators[i].transform.position, cornerLocators[1].transform.forward * maxRayDistance, Color.white);
                Debug.Log(hit.collider.gameObject.name);
                Debug.Log("Not all rays are hitting the same object. No portal will be placed.");
                missedRay = true;
                break;
            }
        }
        for (int i = 4; i < 8; i++)
        {
            if (Physics.Raycast(cornerLocators[i].transform.position, cornerLocators[i].forward * -1, out hit, maxRayDistance) && targetWallBuilder == hit.collider.gameObject)
            {
                Debug.DrawRay(cornerLocators[i].transform.position, cornerLocators[1].transform.forward * hit.distance * -1, Color.yellow);
                Debug.Log("Did Hit at" + hit.point);
                Debug.Log(hit.collider.gameObject.name);
                GameObject holdMe = new GameObject("collisionPoint" + i);
                holdMe.transform.position = hit.point;
                holdMe.transform.rotation = hit.transform.rotation;
                collisionLocators[i] = holdMe;
            }
            else if ((Physics.Raycast(cornerLocators[i].transform.position, cornerLocators[i].forward * -1, out hit, maxRayDistance) && targetWallBuilder != hit.collider.gameObject))
            {
                Debug.DrawRay(cornerLocators[i].transform.position, cornerLocators[1].transform.forward * maxRayDistance * -1, Color.white);
                Debug.Log(hit.collider.gameObject.name);
                Debug.Log("Not all rays are hitting the same object. no portal will be placed.");
                missedRay = true;
                break;
            }
        }
        //if any of the rays failed ot hit an object, or any of the rays hit different objects, delete the list of Collision Locators. Otherwise create a volume from the points.
        if (missedRay)
        {
            DumpList();
        }
        else
        {       
            SaveWallBuilderCorners(targetWallBuilder);
            PlacePortal();
        }
    }

    private void DumpList()
    {
        foreach (GameObject collisionPoint in collisionLocators)
        {
            Destroy(collisionPoint);
        }
    }

    private void PlacePortal()
    {
        ProBuilderMesh quad;

        //if the object is not building a window, assume it is building a door. Move the bottom point (0, 1, 4, 5) to the bottom of the wall
        if (!isWindow)
        {
            collisionLocators[0].gameObject.transform.position = bottomOfWall.ClosestPointOnPlane(collisionLocators[0].transform.position) + collisionLocators[0].transform.up * 0.001f; //this small translation up prevents pieces that are snapped together properly from drilling holes in the floor below them
            collisionLocators[1].gameObject.transform.position = bottomOfWall.ClosestPointOnPlane(collisionLocators[1].transform.position) + collisionLocators[1].transform.up * 0.001f; //this small translation up prevents pieces that are snapped together properly from drilling holes in the floor below them
            collisionLocators[4].gameObject.transform.position = bottomOfWall.ClosestPointOnPlane(collisionLocators[4].transform.position) + collisionLocators[4].transform.up * 0.001f; //this small translation up prevents pieces that are snapped together properly from drilling holes in the floor below them
            collisionLocators[5].gameObject.transform.position = bottomOfWall.ClosestPointOnPlane(collisionLocators[5].transform.position) + collisionLocators[5].transform.up * 0.001f; //this small translation up prevents pieces that are snapped together properly from drilling holes in the floor below them
        }


        quad = ProBuilderMesh.Create(
        new Vector3[] {
            //definate a square in space
            collisionLocators[0].transform.position,
            collisionLocators[1].transform.position,
            collisionLocators[2].transform.position,
            collisionLocators[3].transform.position,
            //define a second square in space
            collisionLocators[4].transform.position,
            collisionLocators[5].transform.position,
            collisionLocators[6].transform.position,
            collisionLocators[7].transform.position
        },
        new Face[] {
            //draw the front quad
            new Face(new int[] {0, 2, 1} ),
            new Face(new int[] {2, 3, 1} ),
            //draw the bottom quad
            new Face(new int[] {4, 0, 5} ),
            new Face(new int[] {0, 1, 5} ),
            //draw the back quad
            new Face(new int[] {6, 4, 7} ),
            new Face(new int[] {4, 5, 7} ),
            //draw the top quad
            new Face(new int[] {2, 6, 3} ),
            new Face(new int[] {6, 7, 3} ),
            //draw the left quad
            new Face(new int[] {0, 4, 2} ),
            new Face(new int[] {4, 6, 2} ),
            //draw the right quad
            new Face(new int[] {3, 7, 1} ),
            new Face(new int[] {7, 5, 1} )
        });

  

        quad.Refresh();
        quad.ToMesh();
        quad.CenterPivot(new int[] { 0, 1, 2, 3, 4, 5, 6, 7 });

        quad.gameObject.name = "Portal";

        quad.gameObject.AddComponent<MeshCollider>();
        quad.gameObject.AddComponent<PortalBuilder>();
        quad.gameObject.tag = "WindowPuncher";



        PassInfoToPortal(quad);
    }

    public void PassInfoToPortal(ProBuilderMesh quad)
    {
        int arrayLength = collisionLocators.Length;
        PortalBuilder targetPortalBuilder = quad.GetComponent<PortalBuilder>();
        FrameBuilder takeFromFrameBuilder = targetWallBuilder.GetComponent<FrameBuilder>();
        for (int i = 0; i < arrayLength; i++)
        {
            collisionLocators[i].transform.parent = quad.transform;
        }
        targetPortalBuilder.cornerLocators = collisionLocators;
        targetPortalBuilder.wallCornerLocators = hitWallCornerLocators;

        targetPortalBuilder.topPlateThicknessMultiplier = takeFromFrameBuilder.topPlateThicknessMultiplier;

        targetPortalBuilder.boardThickness = takeFromFrameBuilder.boardThickness;

        if (takeFromFrameBuilder.isExterior)
        {
            targetPortalBuilder.headerThickness = takeFromFrameBuilder.headerThickness;
        }
        else
        {
            targetPortalBuilder.headerThickness = takeFromFrameBuilder.boardThickness;

        }

        targetPortalBuilder.material1 = takeFromFrameBuilder.material1;
        targetPortalBuilder.material2 = takeFromFrameBuilder.material2;
        targetPortalBuilder.material3 = takeFromFrameBuilder.material3;

        targetPortalBuilder.isWindow = isWindow;

        targetPortalBuilder.myParent = takeFromFrameBuilder.gameObject;
    }

    public void SaveWallBuilderCorners(GameObject WallSegment)
    {
        int arrayLength = WallSegment.GetComponent<FrameBuilder>().cornerLocators.Length;
        for (int i = 0; i < arrayLength; i++)
        {
            hitWallCornerLocators[i] = WallSegment.GetComponent<FrameBuilder>().cornerLocators[i];
        }

        bottomOfWall = new();
        bottomOfWall.Set3Points(hitWallCornerLocators[0].transform.position, hitWallCornerLocators[4].transform.position, hitWallCornerLocators[1].transform.position);
    }

    IEnumerator WaitForTime()
    {
        Debug.Log("Please wait " + waitTime + " second(s)");
        yield return new WaitForSeconds(waitTime);
        Destroy(this.gameObject);
        yield return null;
    }
}
