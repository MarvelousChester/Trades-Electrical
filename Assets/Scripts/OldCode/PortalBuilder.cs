using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.ProBuilder.MeshOperations;

public class PortalBuilder : MonoBehaviour
{
    public GameObject[] cornerLocators = new GameObject[8];

    public Transform[] wallCornerLocators = new Transform[8];

    public Vector3[] leftJackStud = new Vector3[8];
    public Vector3[] leftKingStud = new Vector3[8];

    public Vector3[] rightJackStud = new Vector3[8];
    public Vector3[] rightKingStud = new Vector3[8];

    public Vector3[] headerStud = new Vector3[8];
    public Vector3[] sillStud = new Vector3[8];

    public Material material1, material2, material3;

    public float boardThickness, topPlateThicknessMultiplier, headerThickness;

    private Plane bottomOfWall;
    private Plane topOfWall;

    public GameObject myParent;

    public bool isWindow;


    // Start is called before the first frame update
    void Start()
    {
        bottomOfWall = new();
        bottomOfWall.Set3Points(wallCornerLocators[0].transform.position, wallCornerLocators[4].transform.position, wallCornerLocators[1].transform.position);
        topOfWall = new();
        topOfWall.Set3Points(wallCornerLocators[2].transform.position, wallCornerLocators[3].transform.position, wallCornerLocators[6].transform.position);
        DefineAllArrays();     
        StartCoroutine(WaitForTime());
    }

    public void DefineAllArrays()
    {
        //define the header array
        headerStud[0] = cornerLocators[2].transform.position + (cornerLocators[2].transform.forward * boardThickness);
        headerStud[1] = cornerLocators[3].transform.position + (cornerLocators[3].transform.forward * -boardThickness);
        headerStud[2] = cornerLocators[2].transform.position + (cornerLocators[2].transform.forward * boardThickness) + (cornerLocators[2].transform.up * headerThickness);
        headerStud[3] = cornerLocators[3].transform.position + (cornerLocators[3].transform.forward * -boardThickness) + (cornerLocators[3].transform.up * headerThickness);
        headerStud[4] = cornerLocators[6].transform.position + (cornerLocators[6].transform.forward * boardThickness);
        headerStud[5] = cornerLocators[7].transform.position + (cornerLocators[7].transform.forward * -boardThickness);
        headerStud[6] = cornerLocators[6].transform.position + (cornerLocators[6].transform.forward * boardThickness) + (cornerLocators[6].transform.up * headerThickness);
        headerStud[7] = cornerLocators[7].transform.position + (cornerLocators[7].transform.forward * -boardThickness) + (cornerLocators[7].transform.up * headerThickness);

        //define the lower sill array
        sillStud[0] = cornerLocators[0].transform.position + (cornerLocators[0].transform.up * -boardThickness);
        sillStud[1] = cornerLocators[1].transform.position + (cornerLocators[1].transform.up * -boardThickness);
        sillStud[2] = cornerLocators[0].transform.position;
        sillStud[3] = cornerLocators[1].transform.position;
        sillStud[4] = cornerLocators[4].transform.position + (cornerLocators[4].transform.up * -boardThickness);
        sillStud[5] = cornerLocators[5].transform.position + (cornerLocators[5].transform.up * -boardThickness);
        sillStud[6] = cornerLocators[4].transform.position;
        sillStud[7] = cornerLocators[5].transform.position;



        //define the left jack stud array
        leftJackStud[0] = bottomOfWall.ClosestPointOnPlane(headerStud[0]) + cornerLocators[0].transform.up * boardThickness;
        leftJackStud[1] = bottomOfWall.ClosestPointOnPlane(cornerLocators[2].transform.position) + cornerLocators[0].transform.up * boardThickness;
        leftJackStud[2] = headerStud[0];
        leftJackStud[3] = cornerLocators[2].transform.position;
        leftJackStud[4] = bottomOfWall.ClosestPointOnPlane(headerStud[4]) + cornerLocators[0].transform.up * boardThickness;
        leftJackStud[5] = bottomOfWall.ClosestPointOnPlane(cornerLocators[6].transform.position) + cornerLocators[0].transform.up * boardThickness;
        leftJackStud[6] = headerStud[4];
        leftJackStud[7] = cornerLocators[6].transform.position;

        //define the right jack stud array
        rightJackStud[0] = bottomOfWall.ClosestPointOnPlane(cornerLocators[3].transform.position) + cornerLocators[0].transform.up * boardThickness;
        rightJackStud[1] = bottomOfWall.ClosestPointOnPlane(headerStud[1]) + cornerLocators[0].transform.up * boardThickness;
        rightJackStud[2] = cornerLocators[3].transform.position;
        rightJackStud[3] = headerStud[1];
        rightJackStud[4] = bottomOfWall.ClosestPointOnPlane(cornerLocators[7].transform.position) + cornerLocators[0].transform.up * boardThickness;
        rightJackStud[5] = bottomOfWall.ClosestPointOnPlane(headerStud[5]) + cornerLocators[0].transform.up * boardThickness;
        rightJackStud[6] = cornerLocators[7].transform.position;
        rightJackStud[7] = headerStud[5];



        //define the left king stud array
        leftKingStud[0] = leftJackStud[0] + (cornerLocators[0].transform.forward * boardThickness);
        leftKingStud[1] = leftJackStud[0];
        leftKingStud[2] = topOfWall.ClosestPointOnPlane(leftJackStud[0] + (cornerLocators[0].transform.forward * boardThickness)) + cornerLocators[0].transform.up * -boardThickness * topPlateThicknessMultiplier;
        leftKingStud[3] = topOfWall.ClosestPointOnPlane(leftJackStud[0]) + cornerLocators[0].transform.up * -boardThickness * topPlateThicknessMultiplier;
        leftKingStud[4] = leftJackStud[4] + (cornerLocators[0].transform.forward * boardThickness);
        leftKingStud[5] = leftJackStud[4];
        leftKingStud[6] = topOfWall.ClosestPointOnPlane(leftJackStud[4] + (cornerLocators[0].transform.forward * boardThickness)) + cornerLocators[0].transform.up * -boardThickness * topPlateThicknessMultiplier;
        leftKingStud[7] = topOfWall.ClosestPointOnPlane(leftJackStud[4]) + cornerLocators[0].transform.up * -boardThickness * topPlateThicknessMultiplier;

        //define the right king stud array
        rightKingStud[0] = rightJackStud[1];
        rightKingStud[1] = rightJackStud[1] + (cornerLocators[0].transform.forward * -boardThickness);
        rightKingStud[2] = topOfWall.ClosestPointOnPlane(rightJackStud[1] + (cornerLocators[0].transform.forward * -boardThickness)) + cornerLocators[0].transform.up * -boardThickness * topPlateThicknessMultiplier;
        rightKingStud[3] = topOfWall.ClosestPointOnPlane(rightJackStud[1]) + cornerLocators[0].transform.up * -boardThickness * topPlateThicknessMultiplier;
        rightKingStud[4] = rightJackStud[5];
        rightKingStud[5] = rightJackStud[5] + (cornerLocators[0].transform.forward * -boardThickness);
        rightKingStud[6] = topOfWall.ClosestPointOnPlane(rightJackStud[5] + (cornerLocators[0].transform.forward * -boardThickness)) + cornerLocators[0].transform.up * -boardThickness * topPlateThicknessMultiplier;
        rightKingStud[7] = topOfWall.ClosestPointOnPlane(rightJackStud[5]) + cornerLocators[0].transform.up * -boardThickness * topPlateThicknessMultiplier;
    }

    public void BuildHeader()
    {
        ProBuilderMesh quad = ProBuilderMesh.Create(
            new Vector3[] {
                //definate a square in space
                headerStud[0],
                headerStud[1],
                headerStud[2],
                headerStud[3],
                //define a second square in space
                headerStud[4],
                headerStud[5],
                headerStud[6],
                headerStud[7]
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
        quad.CenterPivot(new int[] { 0, 1, 2, 3, 4, 5, 6, 7 });

        quad.gameObject.name = "Header";
        quad.tag = "TopSill";
        quad.transform.parent = this.gameObject.transform;
    }

    public void BuildSill()
    {
        ProBuilderMesh quad = ProBuilderMesh.Create(
            new Vector3[] {
                //definate a square in space
                sillStud[0],
                sillStud[1],
                sillStud[2],
                sillStud[3],
                //define a second square in space
                sillStud[4],
                sillStud[5],
                sillStud[6],
                sillStud[7]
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
        quad.CenterPivot(new int[] { 0, 1, 2, 3, 4, 5, 6, 7 });

        quad.gameObject.name = "Sill";
        quad.tag = "BottomSill";
        quad.transform.parent = this.gameObject.transform;
    }

    public void BuildLeftJack()
    {
        ProBuilderMesh quad = ProBuilderMesh.Create(
            new Vector3[] {
                //definate a square in space
                leftJackStud[0],
                leftJackStud[1],
                leftJackStud[2],
                leftJackStud[3],
                //define a second square in space
                leftJackStud[4],
                leftJackStud[5],
                leftJackStud[6],
                leftJackStud[7]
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
        quad.CenterPivot(new int[] { 0, 1, 2, 3, 4, 5, 6, 7 });

        quad.gameObject.name = "LeftJack";
        quad.tag = "JackStud";
        quad.transform.parent = this.gameObject.transform;
    }

    public void BuildRightJack()
    {
        ProBuilderMesh quad = ProBuilderMesh.Create(
            new Vector3[] {
                //definate a square in space
                rightJackStud[0],
                rightJackStud[1],
                rightJackStud[2],
                rightJackStud[3],
                //define a second square in space
                rightJackStud[4],
                rightJackStud[5],
                rightJackStud[6],
                rightJackStud[7]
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
        quad.CenterPivot(new int[] { 0, 1, 2, 3, 4, 5, 6, 7 });

        quad.gameObject.name = "RightJack";
        quad.tag = "JackStud";
        quad.transform.parent = this.gameObject.transform;
    }

    public void BuildLeftKing()
    {
        ProBuilderMesh quad = ProBuilderMesh.Create(
            new Vector3[] {
                //definate a square in space
                leftKingStud[0],
                leftKingStud[1],
                leftKingStud[2],
                leftKingStud[3],
                //define a second square in space
                leftKingStud[4],
                leftKingStud[5],
                leftKingStud[6],
                leftKingStud[7],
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
        quad.CenterPivot(new int[] { 0, 1, 2, 3, 4, 5, 6, 7 });

        quad.gameObject.name = "LeftKing";
        quad.tag = "KingStud";
        quad.transform.parent = this.gameObject.transform;
    }

    public void BuildRightKing()
    {
        ProBuilderMesh quad = ProBuilderMesh.Create(
            new Vector3[] {
                //definate a square in space
                rightKingStud[0],
                rightKingStud[1],
                rightKingStud[2],
                rightKingStud[3],
                //define a second square in space
                rightKingStud[4],
                rightKingStud[5],
                rightKingStud[6],
                rightKingStud[7],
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
        quad.CenterPivot(new int[] { 0, 1, 2, 3, 4, 5, 6, 7 });

        quad.gameObject.name = "RightKing";
        quad.tag = "KingStud";
        quad.transform.parent = this.gameObject.transform;
    }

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
        yield return new WaitForSeconds(0.5f);
        BuildHeader();
        if (isWindow)
        {
            BuildSill();
        }
        BuildLeftJack();
        BuildRightJack();
        BuildLeftKing();
        BuildRightKing();
        //this.gameObject.transform.parent = myParent.transform;
        yield return null;
    }


}
