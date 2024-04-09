using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    [Serializable]
    public struct MeasurementMarker
    {
        [Min(0f)] public float length;
        public string displayValueMetric;
        public string displayValueImperial;
        public string displayText;
    }

    public class MeasurementMarkers : MonoBehaviour
    {
        [Header("Marker Lines in World Axes")]
        [SerializeField] private MeasurementMarker downMarker;
        [SerializeField] private MeasurementMarker upMarker;
        [SerializeField] private MeasurementMarker rightMarker;
        [SerializeField] private MeasurementMarker leftMarker;
        [SerializeField] private MeasurementMarker frontMarker;
        [SerializeField] private MeasurementMarker backMarker;

        [Conditional("UNITY_EDITOR")]
        private void OnDrawGizmos()
        {
            Collider itemCollider = GetComponentInChildren<Collider>();
            Vector3 itemCenter = itemCollider.bounds.center;

            Gizmos.DrawLine(itemCenter, itemCenter + (Vector3.forward * frontMarker.length));
            Gizmos.DrawLine(itemCenter, itemCenter + (-Vector3.forward * backMarker.length));
            Gizmos.DrawLine(itemCenter, itemCenter + (Vector3.up * upMarker.length));
            Gizmos.DrawLine(itemCenter, itemCenter + (-Vector3.up * downMarker.length));
            Gizmos.DrawLine(itemCenter, itemCenter + (Vector3.right * rightMarker.length));
            Gizmos.DrawLine(itemCenter, itemCenter + (-Vector3.right * leftMarker.length));
        }

        public Dictionary<Vector3, MeasurementMarker> GetMarkers()
        {
            Dictionary<Vector3, MeasurementMarker> markers = new();

            if (frontMarker.length > 0) { markers.Add(Vector3.forward, frontMarker); }
            if (backMarker.length > 0) { markers.Add(-Vector3.forward, backMarker); }
            if (upMarker.length > 0) { markers.Add(Vector3.up, upMarker); }
            if (downMarker.length > 0) { markers.Add(-Vector3.up, downMarker); }
            if (rightMarker.length > 0) { markers.Add(Vector3.right, rightMarker); }
            if (leftMarker.length > 0) { markers.Add(-Vector3.right, leftMarker); }

            return markers;
        }
    }
}
