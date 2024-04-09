using System;
using UnityEngine;
using VARLab.Navigation.PointClick;

namespace VARLab.TradesElectrical
{
    [Serializable]
    public struct CameraConfigPerWP
    {
        [ReadOnlyEditorField] public Waypoint waypoint;
        [Header("Camera Settings")]
        public Transform lookAtTarget;
        [Min(0f), Tooltip("Low scale = high zoom")] public float zoomScale;

        public CameraConfigPerWP(Waypoint waypoint)
        {
            this.waypoint = waypoint;
            lookAtTarget = null;
            zoomScale = 0.5f;
        }
    }
}
