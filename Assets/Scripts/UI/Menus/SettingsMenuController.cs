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

        public override void Initialize()
        {
            closeButton = Root.Q<Button>(UIHelper.CloseButtonId);
            closeButton.clicked += () => Close();

            measurementUnitsButton = Root.Q<Button>(ButtonMeasurementUnitsId);
            measurementUnitsButton.clicked += UpdateUnits;
            UpdateUnitsLabel();

            Slider sensitivity = Root.Q<Slider>(SliderSensitivityId);
            sensitivity.SetEnabled(false);

            DropdownField qualitySettings = Root.Q<DropdownField>(DropdownQualitySettingsId);
            qualitySettings.choices = QualitySettings.names.ToList(); // TODO add interactability to this
            qualitySettings.index = QualitySettings.GetQualityLevel();
            qualitySettings.SetEnabled(false);

            Toggle shadows = Root.Q<Toggle>(ToggleShadowsId);
            shadows.SetEnabled(false);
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
    }
}
