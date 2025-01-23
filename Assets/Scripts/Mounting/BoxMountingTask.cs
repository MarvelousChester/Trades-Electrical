using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class BoxMountingTask : MountingTask
    {
        [field: SerializeField] public MountableName[] MountableOptions { get; private set; }
        [field: SerializeField] public MountLocation[] LocationOptions { get; private set; }

        [field: SerializeField, Header("Expected Selections")]
        public MountableName CorrectMountable { get; private set; }

        [field: SerializeField] public MountLocation CorrectLocation { get; private set; }

        public MountLocation RequestedLocation { get; set; } = null;
        public MountLocation SelectedLocation { get; set; } = null;

        public MountableAction Action { get; set; } = MountableAction.Move | MountableAction.Replace;

        public override bool IsCorrect()
        {
            bool isLocationCorrect = SelectedLocation == CorrectLocation;
            bool isMountableCorrect = SelectedMountable.Name == CorrectMountable;

            return isLocationCorrect && isMountableCorrect;
        }
    }
}