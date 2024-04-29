using UnityEngine;

namespace VARLab.TradesElectrical
{
    public class MountingTask : MonoBehaviour
    {
        [field: SerializeField]
        public UserTask UserTask { get; private set; }

        [field: SerializeField]
        public MountLocation[] LocationOptions { get; private set; }

        [Header("Expected Selections")]
        [SerializeField] private Mountable correctMountable;
        [SerializeField] private MountLocation correctLocation;

        public Mountable SelectedMountable { get; set; } = Mountable.None;
        public MountLocation SelectedLocation { get; set; } = null;
        public GameObject MountedObjRef { get; set; } = null;
    }
}
