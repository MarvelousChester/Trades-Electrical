using System.Collections.Generic;
using UnityEngine;
using VARLab.StandardUILibrary;

namespace VARLab.TradesElectrical
{
    public class MeasurementSystem : MonoBehaviour
    {
        private LineRenderer lineRendererRef;
        private TooltipSimple tooltipRef;
        private readonly List<LineRenderer> activeLines = new();
        private Camera mainCam;
        private bool isImperial = false;
        private bool shouldTooltipsVisible = false;
        private readonly Dictionary<MeasurementMarker, Vector3> tooltipPositionMap = new();
        private Renderer objectRenderer = null;

        private void Start()
        {
            lineRendererRef = GetComponentInChildren<LineRenderer>(true);
            lineRendererRef.startWidth = 0.004f;
            lineRendererRef.endWidth = 0.004f;
            tooltipRef = GetComponentInChildren<TooltipSimple>(true);
            mainCam = Camera.main;
        }

        private void Update()
        {
            // This is to hide the mirrored tooltip behind the camera. To learn more about this, read
            // https://forum.unity.com/threads/help-to-understand-worldtoscreenpoint.1252557/#post-7962132
            if (objectRenderer != null && !objectRenderer.isVisible)
            {
                tooltipRef.Hide();
                return;
            }

            if (shouldTooltipsVisible)
            {
                UpdateTooltips();
            }
        }

        /// <summary>
        /// Invoked by:
        /// <see cref="EquipmentMounter.showMeasurements"/>
        /// <see cref="EditMountedObject.showMeasurements"/>
        /// </summary>
        /// <param name="markers">Measurement markers to display</param>
        /// <param name="objectCollider">Collider of the mountable object</param>
        public void OnDisplayMeasurements(MeasurementMarkers markers, Collider objectCollider)
        {
            shouldTooltipsVisible = true;
            objectRenderer = objectCollider.GetComponentInChildren<Renderer>();

            Vector3 objectCenter = objectCollider.transform.position;
            // Half-sized bounding box of the object collider
            Vector3 objectHalfSize = objectCollider.bounds.size / 2;

            Dictionary<Vector3, MeasurementMarker> markerMap = markers.GetMarkers();
            foreach (var kvp in markerMap)
            {
                LineRenderer line = Instantiate(lineRendererRef, transform);
                line.name = "Measurement Marker Line";
                line.gameObject.SetActive(true);

                Vector3 direction = kvp.Key;
                MeasurementMarker marker = kvp.Value;
                float distance = marker.length;

                Vector3 startingOffset = Vector3.Scale(objectHalfSize, direction);
                line.SetPosition(0, objectCenter + startingOffset);
                line.SetPosition(1, objectCenter + direction * distance);

                activeLines.Add(line);

                Vector3 tooltipPos = objectCenter + startingOffset;
                tooltipPositionMap.Add(marker, tooltipPos);
            }
        }

        /// <summary>
        /// Invoked:
        /// <see cref="ConfirmSelectionMenuController.ConfirmButtonPressed"/>
        /// <see cref="ConfirmSelectionMenuController.RedoButtonPressed"/>
        /// <see cref="EditMountedObject.hideEditDialog"/>
        /// </summary>
        public void OnHideMarkers()
        {
            foreach(LineRenderer line in activeLines)
            {
                Destroy(line.gameObject);
            }
            activeLines.Clear();
            tooltipRef.Hide();

            shouldTooltipsVisible = false;
            tooltipPositionMap.Clear();
            objectRenderer = null;
        }

        public void ToggleUnits()
        {
            isImperial = !isImperial;
        }

        private void UpdateTooltips()
        {
            foreach (var kvp in tooltipPositionMap)
            {
                MeasurementMarker marker = kvp.Key;
                bool isDisplayValuesEmpty = string.IsNullOrEmpty(marker.displayValueMetric) &&
                    string.IsNullOrEmpty(marker.displayValueImperial);
                string overridenValue = isImperial ? marker.displayValueImperial : marker.displayValueMetric;
                string displayValue = isDisplayValuesEmpty ? marker.length.ToString() : overridenValue;
                // TODO: Find a way to clone multiple tooltips. Currently tooltips are working for a single
                // measurement line.
                tooltipRef.SetLabel($"{displayValue} {marker.displayText}");

                Vector3 tooltipPos = kvp.Value;
                Vector3 screenPos = mainCam.WorldToScreenPoint(tooltipPos);
                tooltipRef.Move(new Rect(screenPos.x, screenPos.y, 0.0f, 0.0f), ITooltip.TooltipFloat.Bottom);
                tooltipRef.Show();
            }
        }
    }
}
