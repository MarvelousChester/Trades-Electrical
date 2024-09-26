using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{

    /// <summary>
    ///     UI controller for the Settings menu, handling settings for gameplay and graphics
    /// </summary>
    public class SettingsMenuController : MenuController
    {
        // Element identifiers
        public const string ButtonMeasurementUnitsId = "BtnMeasurementUnits";
        public const string SliderSensitivityId = "SliderMouseSensitivity";
        public const string DropdownQualitySettingsId = "DropdownQualitySettings";
        public const string ToggleShadowsId = "ToggleShadows";

        // Labels
        public const string LabelImperial = "Imperial (inches)";
        public const string LabelMetric = "Metric (mm)";


        [Header("GameObject References")]
        public MeasurementSystem MeasurementSystem;

        private Button closeButton;
        private Button measurementUnitsButton;
        private Slider mouseSensitivitySlider;
        private DropdownField qualitySettings;
        private Toggle shadowsToggle;

        public override void Initialize()
        {
            closeButton = Root.Q<Button>(UIHelper.CloseButtonId);
            closeButton.clicked += () => Close();

            measurementUnitsButton = Root.Q<Button>(ButtonMeasurementUnitsId);
            measurementUnitsButton.clicked += UpdateUnits;
            UpdateUnitsLabel();

            // TODO add functionality to the mouse sensitivity slider
            mouseSensitivitySlider = Root.Q<Slider>(SliderSensitivityId);
            mouseSensitivitySlider.SetEnabled(false);
            
            qualitySettings = Root.Q<DropdownField>(DropdownQualitySettingsId);
            qualitySettings.choices = QualitySettings.names.ToList();
            qualitySettings.RegisterValueChangedCallback(evt => UpdateQualityLevel(evt.previousValue, evt.newValue));

            // Perhaps change this to a slider for "Shadow Quality" with 
            // options off-low-high which map to Disable, HardOnly, All
            shadowsToggle = Root.Q<Toggle>(ToggleShadowsId);
            shadowsToggle.RegisterValueChangedCallback(evt =>
            {
                QualitySettings.shadows = 
                    evt.newValue ? ShadowQuality.All : ShadowQuality.Disable; 
            });
        }

        public override void Open()
        {
            UpdateUnitsLabel();
            UpdateQualityLevelLabel();
            UpdateShadowsValue();

            base.Open();
        }

        private void UpdateUnits()
        {
            MeasurementSystem.ToggleUnits();
            UpdateUnitsLabel();
        }

        private void UpdateUnitsLabel()
        {
            measurementUnitsButton.text = 
                MeasurementSystem.IsImperial ? LabelImperial : LabelMetric;
        }

        /// <summary>
        ///     Based on the selection indicated by the Quality Level dropdown,
        ///     attempts to set the application quality level at runtime
        /// </summary>
        /// <param name="current">Current selection from dropdown, as a string</param>
        /// <param name="level">New selection from dropdown, as a string</param>
        private void UpdateQualityLevel(string current, string level)
        {
            if (level.Equals(current)) { return; }
            
            int index = Array.IndexOf(QualitySettings.names, level);
            if (index == -1) { return; }

            // Apply settings
            QualitySettings.SetQualityLevel(index);
            UpdateShadowsValue();
        }

        private void UpdateQualityLevelLabel()
        {
            qualitySettings.SetValueWithoutNotify(QualitySettings.names[QualitySettings.GetQualityLevel()]);
        }

        private void UpdateShadowsValue()
        {
            shadowsToggle.SetValueWithoutNotify(QualitySettings.shadows != ShadowQuality.Disable);
        }
    }
}
