using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;
using System.Collections.Generic;

namespace VARLab.DLX
{
    [RequireComponent(typeof(SplineContainer))]
    [RequireComponent(typeof(SplineExtrude))]
    public class Wire : MonoBehaviour
    {
        private List<Vector3> points;
        public List<Vector3> Points
        {
            set
            {
                points = value;
                GenerateWireMesh();
            }
        }

        private SplineContainer splineContainer;
        private Spline spline;
        private SplineExtrude extrude;

        public void AddWirePoint(Vector3 point, TangentMode mode = TangentMode.AutoSmooth)
        {
            BezierKnot newKnot;

            if (points == null) // First point
            {
                splineContainer = GetComponent<SplineContainer>();
                spline = splineContainer.AddSpline();

                points = new List<Vector3> { point };

                newKnot = new BezierKnot(float3.zero);
                spline.Add(newKnot, mode);
            }
            else
            {
                points.Add(point);

                float knotX = point.x - points[0].x;
                float knotY = point.y - points[0].y;
                float knotZ = point.z - points[0].z;
                newKnot = new BezierKnot(new float3(knotX, knotY, knotZ));
                spline.Add(newKnot, mode);
            }

            extrude = GetComponent<SplineExtrude>();
            extrude.Container = splineContainer;
            extrude.Rebuild();
            extrude.enabled = true;
        }

        public void RemoveLastWirePoint()
        {
            spline.RemoveAt(spline.Count - 1);
            extrude.Rebuild();
        }

        private void GenerateWireMesh()
        {
            splineContainer = GetComponent<SplineContainer>();
            spline = splineContainer.AddSpline();

            BezierKnot[] knots = new BezierKnot[points.Count];

            for (int i = 0; i < points.Count; i++)
            {
                Vector3 currentPoint = points[i];
                Vector3 initialPoint = points[0];

                float knotX = currentPoint.x - initialPoint.x;
                float knotY = currentPoint.y - initialPoint.y;
                float knotZ = currentPoint.z - initialPoint.z;
                knots[i] = new BezierKnot(new float3(knotX, knotY, knotZ));

                bool isEdgeKnot = (i == 0 || i == points.Count - 1);
                TangentMode tangentMode = isEdgeKnot ? TangentMode.Linear : TangentMode.AutoSmooth;
                spline.Add(knots[i], tangentMode);
            }

            SplineExtrude extrude = GetComponent<SplineExtrude>();
            extrude.Container = splineContainer;
            extrude.Rebuild();
            extrude.enabled = true;
        }
    }
}
