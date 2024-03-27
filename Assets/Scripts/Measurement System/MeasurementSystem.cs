using ArchUnitNET.Domain.Extensions;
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
        private Item[] items;
        private Camera mainCam;
        private bool isImperial = false;

        private void Awake()
        {
            lineRendererRef = GetComponentInChildren<LineRenderer>(true);
            tooltipRef = GetComponentInChildren<TooltipSimple>(true);
            items = FindObjectsByType<Item>(
                sortMode: FindObjectsSortMode.None,
                findObjectsInactive: FindObjectsInactive.Include);
            mainCam = Camera.main;
        }

        private void OnEnable()
        {
            foreach (Item item in items)
            {
                item.DisplayMeasurementMarkers += OnDisplayMeasurements;
                item.HideMeasurementMarkers += OnHideMarkers;
            }
        }

        private void OnDisable()
        {
            foreach (Item item in items)
            {
                item.DisplayMeasurementMarkers -= OnDisplayMeasurements;
                item.HideMeasurementMarkers -= OnHideMarkers;
            }
        }

        private void OnDisplayMeasurements(MeasurementMarkers markers)
        {
            Transform objectTransform = markers.gameObject.transform;
            Vector3 objectPosition = objectTransform.position;
            // Half-sized bounding box of the object collider
            Vector3 objectHalfSize = markers.GetComponentInChildren<BoxCollider>().bounds.extents;

            Dictionary<Vector3, MeasurementMarker> markerMap = markers.GetMarkers();
            foreach(var kvp in markerMap)
            {
                LineRenderer line = Instantiate(lineRendererRef, transform);
                line.name = "Measurement Marker Line";
                line.gameObject.SetActive(true);

                Vector3 direction = kvp.Key;
                MeasurementMarker marker = kvp.Value;
                float distance = marker.length;

                Vector3 startingOffset = Vector3.Scale(objectHalfSize, direction);
                line.SetPosition(0, objectPosition + startingOffset);
                line.SetPosition(1, objectPosition + direction * distance);

                activeLines.Add(line);

                bool isDisplayValuesEmpty = marker.displayValueMetric.IsNullOrEmpty() &&
                    marker.displayValueImperial.IsNullOrEmpty();
                string overridenValue = isImperial ? marker.displayValueImperial : marker.displayValueMetric;
                string displayValue = isDisplayValuesEmpty ? marker.length.ToString() : overridenValue;
                
                // TODO: Find a way to clone multiple tooltips. Currently tooltips are working for a single
                // measurement line.
                tooltipRef.SetLabel($"{displayValue} {marker.displayText}");
                var tooltipPos = objectPosition + startingOffset;
                var screenPos = mainCam.WorldToScreenPoint(tooltipPos);
                tooltipRef.Move(new Rect(screenPos.x, screenPos.y, 0.0f, 0.0f), ITooltip.TooltipFloat.Bottom);
                tooltipRef.Show();
            }
        }

        private void OnHideMarkers()
        {
            foreach(LineRenderer line in activeLines)
            {
                Destroy(line.gameObject);
            }
            activeLines.Clear();
            tooltipRef.Hide();
        }

        public void ToggleUnits()
        {
            isImperial = !isImperial;
        }
    }
}
