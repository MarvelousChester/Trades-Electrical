using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using UnityEditor;
//using UnityEditor.Splines;
using Unity.Mathematics;
using System;
using UnityEditor.Splines;


/*
This script allows us to create a tube or wire with a custom defined cross section.
The existing Spline Extruder that comes in the Unity package only allows for shapes with regularly spaced
faces, such as triangular prisms, rectangualr prisms, and cylinders.

There are some limitations on what cross sections can be used - mainly that the cross section must have vertices
that can be ordered clockwise while following an edge.

This system should be attached to a spline that has a Spline Instantiate script attached and defined.

Multiple meshes can be applied ot the spline extruder, but they must have an identical vertex count in order to have any semblance of correct behavior
Your milage may still vary on this.

It is possible to get some finer control of the objects from the Spline Instantiate are baked down, but this is not required
*/

[ExecuteInEditMode]
[RequireComponent(typeof(SplineInstantiate))]
public class CustomMeshSplineExtrude : MonoBehaviour
{
    [SerializeField]
    private SplineContainer splineContainer;

    [SerializeField]
    private int splineIndex;
    [SerializeField]
    [Range(0f, 1f)]
    private float time;

    float3 position;
    float3 tangent;
    float3 upVector;


    public List<Vector3>[] allPoints;
    public List<GameObject> allMeshes;

    public Material appliedMaterial;


    private GameObject meshObject;
    private Mesh meshofMeshObject;

    private Vector3[] meshVerts;// = new Vector3[];
    private Vector2[] meshUVs;// = new Vector2[];
    private int[] meshTris;// = new int[];

    //subscribe tot he functionality only when the compnent is enabled
    private void OnEnable()
    {
        Spline.Changed += OnSplineChanged;
    }

    private void OnDisable()
    {
        Spline.Changed -= OnSplineChanged;
    }

    //automatically disables this script when the spline that owns it is no longer selected. Failing to do so may result in a LOT of lag as more splines with this component are added. 
    private void Update()
    {
        if (!Selection.Contains(this.gameObject))
        {
            this.enabled = false;
        }
    }

    private void OnSplineChanged(Spline arg1)
    {
        splineContainer.Evaluate(splineIndex, time, out position, out tangent, out upVector);
        GatherMe();
        FaceWinder();
    }

    private void OnSplineChanged(Spline arg1, int arg2, SplineModification arg3)
    {
        splineContainer.Evaluate(splineIndex, time, out position, out tangent, out upVector);
        GatherMe();     
        FaceWinder();
    }

    public void GatherMe()
    {
        if (meshObject != null)
        {
            DestroyImmediate(meshObject);
        }
        
        
        allMeshes.Clear();
        //set up the mesh and gameobject that will have the mesh put inside of it. 
        meshofMeshObject = new Mesh();
        meshofMeshObject.name = "poly_CustomWireRun_" + gameObject.name;

        meshObject = new GameObject("WireRun_" + gameObject.name, typeof(MeshRenderer), typeof(MeshFilter));
        meshObject.GetComponent<MeshFilter>().sharedMesh = meshofMeshObject;


        //Collect all children of this object. Objects see themselves as children when grabbed  this way.
        foreach (Transform child in transform.GetComponentsInChildren<Transform>())
        {
            //discard this object's self, as well as any children without mesh filters
            if (child != gameObject.transform && child.gameObject.GetComponent<MeshFilter>() != null)
            {
                allMeshes.Add(child.gameObject);
            }       
        }
        allPoints = new List<Vector3>[allMeshes.Count];
        
        int i = 0;
        foreach (GameObject obj in allMeshes)
        {
            SortPoints(i, obj.GetComponent<MeshFilter>().sharedMesh);
            i++;
        }
    }

    public void SortPoints(int loop, Mesh ringMeshInstance)
    {
        List<Vector3> ringMeshPoints;
        Vector3 centerRingMesh = ringMeshInstance.bounds.center;

        ringMeshPoints = new List<Vector3>(ringMeshInstance.vertices);

        //sort the vertices radially around the center, going clockwise from the top. 
        //this can account for many shapes, but not those that are overly complex, or that have repeating layers
        ringMeshPoints.Sort((x, y) =>
        {

            float angleA = Vector3.SignedAngle(new Vector3(0, -1, 0), x.normalized, Vector3.forward);
            float angleB = Vector3.SignedAngle(new Vector3(0, -1, 0), y.normalized, Vector3.forward);

            if (angleA > angleB)
            {
                return 1;
            }
            if (angleA < angleB)
            {
                return -1;
            }
            else
            {
                return 0;
            }
        });

        //Move the coordinates from local space to world space. ((Commented out)) Place a marker object at each of these points.
        for (int i = 0; i < ringMeshPoints.Count; i++)
        {
            Vector3 worldVertexPosition = allMeshes[loop].transform.TransformPoint(ringMeshPoints[i]);
            ringMeshPoints[i] = worldVertexPosition;
        }

        allPoints[loop] = ringMeshPoints;

    }
     private void FaceWinder()
    {
        int countVerts = allPoints.Length * allPoints[0].Count;
        int currentVert = 0;
     
        meshVerts = new Vector3[countVerts];
        meshUVs = new Vector2[countVerts];
        meshTris = new int[(countVerts - allPoints[0].Count) * 2 * 3];

        //loop through and place all stored verts so they can be used to begin to draw the shape
        for (int i = 0; i < allPoints.Length; i++)
        {
            for (int j = 0; j < allPoints[i].Count; j++)
            {
                meshVerts[currentVert] = allPoints[i][j];
                currentVert++;
            }
        }

        meshofMeshObject.vertices = meshVerts;
        
        int triSpot = 0;
        for (int i = 0; i < meshofMeshObject.vertices.Length - allPoints[0].Count; i++)
        {
            if ((i + 1) % allPoints[0].Count == 0)
            {
                meshTris[triSpot] = i;
                triSpot++;
                meshTris[triSpot] = i - allPoints[0].Count + 1;
                triSpot++;
                meshTris[triSpot] = i + 1;
                triSpot++;

                meshTris[triSpot] = i;
                triSpot++;
                meshTris[triSpot] = i + 1;
                triSpot++;
                meshTris[triSpot] = i + allPoints[0].Count;
                triSpot++;
            }
            else
            {
                meshTris[triSpot] = i;
                triSpot++;
                meshTris[triSpot] = i + allPoints[0].Count + 1;
                triSpot++;
                meshTris[triSpot] = i + allPoints[0].Count;
                triSpot++;

                meshTris[triSpot] = i;
                triSpot++;
                meshTris[triSpot] = i + 1;
                triSpot++;
                meshTris[triSpot] = i + allPoints[0].Count + 1;
                triSpot++;
            }
        }

        meshofMeshObject.triangles = meshTris;

        meshObject.GetComponent<MeshRenderer>().sharedMaterial = appliedMaterial;

        Debug.Log("Mesh Count is: " + allPoints.Length);
        Debug.Log("Vert Count pre mesh is: " + allPoints[0].Count);
        Debug.Log("The total number of vertices is: " + countVerts);
        Debug.Log("The total number of expected faces (without end caps) is: " + ((countVerts - allPoints[0].Count) *2));
        Debug.Log("We will need an array of the length of " + (((countVerts - allPoints[0].Count) * 2) * 3));
        Debug.Log("--------------");
    }
}
