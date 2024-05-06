using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class TaskHandler : MonoBehaviour
    {
        [SerializeField] private UnityEvent showEquipmentSelectionMenu = new();
        [SerializeField] private UnityEvent<UserTask> taskStarted = new();
        [SerializeField] private UnityEvent<UserTask> taskCompleted = new();
        [SerializeField] private GameObject locationMarker;

        public UserTask CurrentTask { get; private set; } = UserTask.None;

        private readonly Dictionary<UserTask, MountingTask> mountingTaskMap = new();
        private readonly HashSet<UserTask> completedMountingTasks = new();

        private void Awake()
        {
            MountingTask[] tasks =
                FindObjectsByType<MountingTask>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (MountingTask task in tasks)
            {
                mountingTaskMap.Add(task.UserTask, task);
            }
        }

        /// <summary>
        /// Invoked by Task Handler -> Canvas -> Button Container Left button's OnClick events/>
        /// </summary>
        public void OnMountingTaskClick(int taskValue)
        {
            CurrentTask = (UserTask)taskValue;
            if (completedMountingTasks.Contains(CurrentTask))
            {
                Debug.LogWarning($"Task: {CurrentTask} already completed!");
                return;
            }
            showEquipmentSelectionMenu?.Invoke();
            EnableTaskSpecificLocations(CurrentTask);
            taskStarted?.Invoke(CurrentTask);
        }

        /// <summary>
        /// Invoked by <see cref="ItemSelectionMenuController.ItemSelected"/>
        /// </summary>
        public void OnMountableSelection(Mountable selectedMountable)
        {
            MountingTask mountingTask = mountingTaskMap[CurrentTask];
            foreach (MountLocation mountLoc in mountingTask.LocationOptions)
            {
                if (mountLoc.MountedItem == Mountable.None)
                {
                    mountLoc.SpawnOptionMarker(locationMarker, selectedMountable);
                }
            }
        }

        /// <summary>
        /// Invoked by <see cref="ItemSelectionMenuController.menuClosed"/>
        /// </summary>
        public void OnIncompleteEquipmentSelection()
        {
            CurrentTask = UserTask.None;
        }

        /// <summary>
        /// Invoked by <see cref="EquipmentMounter.mountingFinalized"/>
        /// </summary>
        /// <param name="location">Mounted location</param>
        /// <param name="mountedObj">Reference to mounted GameObject</param>
        public void OnEquipmentMounted(MountLocation location, GameObject mountedObj)
        {
            if (CurrentTask == UserTask.None)
            {
                Debug.LogError("Trying to mount an item without a task!");
                return;
            }

            MountingTask mountingTask = mountingTaskMap[CurrentTask];
            mountingTask.SelectedLocation = location;
            mountingTask.SelectedMountable = location.MountedItem;
            mountingTask.MountedObjRef = mountedObj;

            completedMountingTasks.Add(CurrentTask);
            taskCompleted?.Invoke(CurrentTask);
            CurrentTask = UserTask.None;
        }

        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.redoButtonPressed"/>
        /// </summary>
        public void OnMountRedo()
        {
            EnableTaskSpecificLocations(CurrentTask);
        }

        private void EnableTaskSpecificLocations(UserTask task)
        {
            MountingTask mountingTask = mountingTaskMap[task];
            foreach (MountLocation mountLoc in mountingTask.LocationOptions)
            {
                if (mountLoc.MountedItem == Mountable.None)
                {
                    mountLoc.Enable(true);
                }
            }
        }
    }
}
