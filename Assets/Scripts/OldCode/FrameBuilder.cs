using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.ProBuilder.MeshOperations;

public class FrameBuilder : MonoBehaviour
{
    [SerializeField]
    public Material material1, material2, material3;

    [SerializeField]
    public bool isExterior = false;

    [SerializeField]
    public float boardThickness = 0.038f, topPlateThicknessMultiplier = 2, studDistance = 0.4f, headerThickness = 0.184f;
    //[SerializeField]
    public Transform[] cornerLocators;

    public float sectionLength, remainder, waitTime;

    public List<Vector3> studMarkers;



    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(WaitForTime());
        isExterior = isExterior;
    }

    //a base function that was used to generate teh other functions in this document. This exact function was not used. 
    public void CreatePrism()
    {
        ProBuilderMesh quad = ProBuilderMesh.Create(
            new Vector3[] {
                //definate a square in space
                cornerLocators[0].position,
                cornerLocators[1].position,
                cornerLocators[2].position,
                cornerLocators[3].position,
                //define a second square in space
                cornerLocators[4].position,
                cornerLocators[5].position,
                cornerLocators[6].position,
                cornerLocators[7].position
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
        RandomMaterial(quad);
        quad.Refresh();
        quad.ToMesh();
    }

    //build the bottom section of the wall segment
    public void CreateBottom()
    {
        ProBuilderMesh quad = ProBuilderMesh.Create(
            new Vector3[] {
                //definate a square in space
                cornerLocators[0].position,
                cornerLocators[1].position,
                cornerLocators[0].position + (cornerLocators[0].up * boardThickness),
                cornerLocators[1].position + (cornerLocators[1].up * boardThickness),
                //define a second square in space
                cornerLocators[4].position,
                cornerLocators[5].position,
                cornerLocators[4].position + (cornerLocators[4].up * boardThickness),
                cornerLocators[5].position + (cornerLocators[5].up * boardThickness)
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
        quad.gameObject.AddComponent<MeshCollider>();

        RandomMaterial(quad);

        quad.Refresh();
        quad.ToMesh();
        quad.CenterPivot(new int[] {0, 1, 2, 3, 4, 5, 6, 7} );

        quad.name = "BottomPlate";
        quad.tag = "Plate";
        //quad.transform.parent = this.gameObject.transform;
    }

    //build the top plate of the wall section
    public void CreateTop()
    {
        ProBuilderMesh quad = ProBuilderMesh.Create(
            new Vector3[] {
                //definate a square in space
                cornerLocators[2].position + (cornerLocators[2].up * -topPlateThicknessMultiplier * boardThickness),
                cornerLocators[3].position + (cornerLocators[3].up * -topPlateThicknessMultiplier * boardThickness),
                cornerLocators[2].position,
                cornerLocators[3].position,
                //define a second square in space
                cornerLocators[6].position + (cornerLocators[6].up * -topPlateThicknessMultiplier * boardThickness),
                cornerLocators[7].position + (cornerLocators[7].up * -topPlateThicknessMultiplier * boardThickness),
                cornerLocators[6].position,
                cornerLocators[7].position,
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
        quad.gameObject.AddComponent<MeshCollider>();
        RandomMaterial(quad);
        quad.Refresh();
        quad.ToMesh();
        quad.CenterPivot(new int[] { 0, 1, 2, 3, 4, 5, 6, 7 });

        quad.name = "TopPlate";
        quad.tag = "Plate";
        //quad.transform.parent = this.gameObject.transform;
    }

    //create locators along the lenth of the object to create studs at
    public void PlaceStudMarkers()
    {
        //store the length of the placeholder volume and find the position of the 0th locator for reference
        sectionLength = Vector3.Distance(cornerLocators[0].position, cornerLocators[4].position);
        float beginningPlacement = 0;
        float currentPlacement = beginningPlacement;
        while (currentPlacement < beginningPlacement + sectionLength)
        {
            studMarkers.Add(cornerLocators[0].position + cornerLocators[0].forward * currentPlacement + cornerLocators[0].up * boardThickness);
            currentPlacement += studDistance;
        }

        remainder = sectionLength % studDistance;

        if (remainder != 0)
        {
            currentPlacement = sectionLength - boardThickness;
            studMarkers.Add(cornerLocators[0].position + cornerLocators[0].forward * currentPlacement + cornerLocators[0].up * boardThickness);
        }

        int totalStudMarkers = studMarkers.Count;
        for (int i = 0; i < totalStudMarkers; i++)
        {
            if (i == totalStudMarkers - 1)
            {
                CreateStuds(studMarkers[i], true);
            }
            else
            {
                CreateStuds(studMarkers[i], false);
            }        
        }
    }

    //builds studs at each generated stud marker
    public void CreateStuds(Vector3 markerLocation, bool isLast)
    {
        ProBuilderMesh quad = ProBuilderMesh.Create(
            new Vector3[] {
                //definate a square in space reletive to the location and facing of the maker
                markerLocation,
                markerLocation + (cornerLocators[0].right * transform.localScale.x),
                markerLocation + (cornerLocators[0].up * (transform.localScale.y - (topPlateThicknessMultiplier+1)*boardThickness)),
                markerLocation + (cornerLocators[0].right * transform.localScale.x) + (cornerLocators[0].up * (transform.localScale.y - (topPlateThicknessMultiplier+1)*boardThickness)),

                //define a second square in space, reletive to the location and facing of the maker at the thickness of the stud
                markerLocation + (cornerLocators[0].forward * boardThickness),
                markerLocation + (cornerLocators[0].right * transform.localScale.x) + (cornerLocators[0].forward * boardThickness),
                markerLocation + (cornerLocators[0].up * (transform.localScale.y - (topPlateThicknessMultiplier+1)*boardThickness)) + (cornerLocators[0].forward * boardThickness),
                markerLocation + (cornerLocators[0].right * transform.localScale.x) + (cornerLocators[0].up * (transform.localScale.y - (topPlateThicknessMultiplier+1)*boardThickness)) + (cornerLocators[0].forward * boardThickness)
            },
            new Face[] {
                //draw the front quad
                new Face(new int[] {0, 2, 1} ),
                new Face(new int[] {2, 3, 1} ),
                //draw the bottom quad, which is not needed as it should always be on top of another quad
                //new Face(new int[] {4, 0, 5} ),
                //new Face(new int[] {0, 1, 5} ),
                //draw the back quad
                new Face(new int[] {6, 4, 7} ),
                new Face(new int[] {4, 5, 7} ),
                //draw the top quad, which is not needed as it should always be beneath another quad
                //new Face(new int[] {2, 6, 3} ),
                //new Face(new int[] {6, 7, 3} ),
                //draw the left quad
                new Face(new int[] {0, 4, 2} ),
                new Face(new int[] {4, 6, 2} ),
                //draw the right quad
                new Face(new int[] {3, 7, 1} ),
                new Face(new int[] {7, 5, 1} )
        });
        quad.gameObject.AddComponent<MeshCollider>();
  
        RandomMaterial(quad);
        quad.Refresh();
        quad.ToMesh();
        quad.CenterPivot(new int[] { 0, 1, 2, 3, 4, 5, 6, 7 });
        /*if (isLast)
        {
            do something to blow up any overlapping studs;
        }*/
        CheckPortalOverlap(quad);

        quad.name = "Stud" + markerLocation.z;
        quad.gameObject.tag = "Stud";
        //quad.transform.parent = this.gameObject.transform;
    }

    //check if a window puncher is overlapping each stud. Shorten the studs that are bisecting window punchers
    public void CheckPortalOverlap(ProBuilderMesh quad)
    {
        Collider[] bisectors = Physics.OverlapBox(quad.transform.position, quad.GetComponent<MeshCollider>().bounds.extents);

        Vector3[] vertArray = quad.VerticesInWorldSpace();

        foreach (Collider bisectingObject in bisectors)
        {
            PortalBuilder bisectorsPortalBuilder = bisectingObject.gameObject.GetComponent<PortalBuilder>();

            //If a stud bisects a jackstud or kingstud, destroy th overlapping generic stud.
            if (bisectingObject.tag == "KingStud" || bisectingObject.tag == "JackStud")
            {
                Destroy(quad.gameObject);
                return;
            }

            //If two studs are placed inside one anotehr (perhaps because the final stud was less than the stud distance apart), destroy the OTHER object, not the one performing the test
            if (bisectingObject.tag == "Stud")
            {
                Destroy(bisectingObject.gameObject);
                return;
            }


            if (bisectorsPortalBuilder != null)
            {
                Plane topOfSill = new();
                topOfSill.Set3Points(bisectorsPortalBuilder.headerStud[2], bisectorsPortalBuilder.headerStud[6], bisectorsPortalBuilder.headerStud[3]);

                ProBuilderMesh quadTop = ProBuilderMesh.Create(
                new Vector3[] {
                //definate a square in space
                topOfSill.ClosestPointOnPlane(vertArray[2]),
                topOfSill.ClosestPointOnPlane(vertArray[3]),
                vertArray[2],
                vertArray[3],
                //define a second square in space
                topOfSill.ClosestPointOnPlane(vertArray[6]),
                topOfSill.ClosestPointOnPlane(vertArray[7]),
                vertArray[6],
                vertArray[7]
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
                RandomMaterial(quadTop);
                quadTop.Refresh();
                quadTop.ToMesh();
                quadTop.CenterPivot(new int[] { 0, 1, 2, 3, 4, 5, 6, 7 });

                quadTop.name = "TopCrippleStud";
                quadTop.tag = "CrippleStud";
                //quadTop.transform.parent = this.gameObject.transform;

                //build the bottom cripple studs, but only if the object is a window
                if (bisectorsPortalBuilder.isWindow)
                {
                    Plane bottomOfSill = new();
                    bottomOfSill.Set3Points(bisectorsPortalBuilder.sillStud[0], bisectorsPortalBuilder.sillStud[4], bisectorsPortalBuilder.sillStud[1]);

                    ProBuilderMesh quadBottom = ProBuilderMesh.Create(
                    new Vector3[] {
                //definate a square in space
                vertArray[0],
                vertArray[1],
                bottomOfSill.ClosestPointOnPlane(vertArray[0]),
                bottomOfSill.ClosestPointOnPlane(vertArray[1]),

                //define a second square in space
                vertArray[4],
                vertArray[5],
                bottomOfSill.ClosestPointOnPlane(vertArray[4]),
                bottomOfSill.ClosestPointOnPlane(vertArray[5])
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
                    RandomMaterial(quadBottom);
                    quadBottom.Refresh();
                    quadBottom.ToMesh();
                    quadBottom.CenterPivot(new int[] { 0, 1, 2, 3, 4, 5, 6, 7 });

                    quadBottom.name = "BottomCrippleStud";
                    quadBottom.tag = "CrippleStud";
                    //quadBottom.transform.parent = this.gameObject.transform;
                }
                Destroy(quad.gameObject);
            }
            
        }
    }

    //assing a random material to an object that was created. called each time an object is created. 
    public void RandomMaterial(ProBuilderMesh quad)
    {
        int rnd = Random.Range(1, 4);
        switch (rnd)
        {
            case 1:
                quad.SetMaterial(quad.faces, material1);
                break;
            case 2:
                quad.SetMaterial(quad.faces, material2);
                break;
            case 3:
                quad.SetMaterial(quad.faces, material3);
                break;
            default:
                quad.SetMaterial(quad.faces, material1);
                break;
        }
    }
    IEnumerator WaitForTime()
    {
        Debug.Log("Please wait " + waitTime + " second(s)");
        yield return new WaitForSeconds(waitTime);
        this.GetComponent<BoxCollider>().enabled = false;
        CreateBottom();
        CreateTop();
        PlaceStudMarkers();
        GetComponent<MeshRenderer>().enabled = false;
        yield return null;
    }

}
