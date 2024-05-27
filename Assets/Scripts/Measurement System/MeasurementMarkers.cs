using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    // TODO: Consider converting this to a class since we need to pass references of this.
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

        public Dictionary<MeasurementMarker, Vector3> GetMarkers()
        {
            Dictionary<MeasurementMarker, Vector3> markers = new();

            if (frontMarker.length > 0) { markers.Add(frontMarker, Vector3.forward); }
            if (backMarker.length > 0) { markers.Add(backMarker, -Vector3.forward); }
            if (upMarker.length > 0) { markers.Add(upMarker,Vector3.up); }
            if (downMarker.length > 0) { markers.Add(downMarker, -Vector3.up); }
            if (rightMarker.length > 0) { markers.Add(rightMarker, Vector3.right); }
            if (leftMarker.length > 0) { markers.Add(leftMarker, -Vector3.right); }

            return markers;
        }
    }
}
