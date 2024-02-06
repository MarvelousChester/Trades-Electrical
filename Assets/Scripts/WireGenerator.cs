using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

namespace VARLab.DLX
{
    public class WireGenerator : MonoBehaviour
    {
        [SerializeField] private Transform[] points;

        private void Start()
        {
            SplineContainer splineContainer = GetComponentInChildren<SplineContainer>();
            var spline = splineContainer.AddSpline();

            var knots = new BezierKnot[points.Length];

            for (int i = 0; i < points.Length; i++)
            {
                Vector3 currentPoint = points[i].position;
                Vector3 initialPoint = points[0].position;

                float knotX = currentPoint.x - initialPoint.x;
                float knotY = currentPoint.y - initialPoint.y;
                float knotZ = currentPoint.z - initialPoint.z;
                knots[i] = new BezierKnot(new float3(knotX, knotY, knotZ));

                bool isEdgeKnot = (i == 0 || i == points.Length - 1);
                TangentMode tangentMode = isEdgeKnot ? TangentMode.Linear : TangentMode.AutoSmooth;
                spline.Add(knots[i], tangentMode);
            }

            SplineExtrude extrude = splineContainer.GetComponent<SplineExtrude>();
            extrude.Container = splineContainer;
            extrude.Rebuild();
            extrude.enabled = true;
        }
    }
}
