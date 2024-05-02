using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class TaskHandler : MonoBehaviour
    {
        [SerializeField] private UnityEvent showEquipmentSelectionMenu = new();
        [SerializeField] private UnityEvent<UserTask> taskCompleted = new();
        [SerializeField] private GameObject locationMarker;

        private readonly Dictionary<UserTask, MountingTask> mountingTaskMap = new();
        private readonly HashSet<UserTask> completedMountingTasks = new();
        private UserTask currentTask = UserTask.None;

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
            currentTask = (UserTask)taskValue;
            if (completedMountingTasks.Contains(currentTask))
            {
                Debug.LogWarning($"Task: {currentTask} already completed!");
                return;
            }
            showEquipmentSelectionMenu?.Invoke();
            EnableTaskSpecificLocations(currentTask);
        }

        /// <summary>
        /// Invoked by <see cref="ItemSelectionMenuController.ItemSelected"/>
        /// </summary>
        public void OnMountableSelection(Mountable selectedMountable)
        {
            MountingTask mountingTask = mountingTaskMap[currentTask];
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
            currentTask = UserTask.None;
        }

        /// <summary>
        /// Invoked by <see cref="EquipmentMounter.mountingFinalized"/>
        /// </summary>
        /// <param name="location">Mounted location</param>
        /// <param name="mountedObj">Reference to mounted GameObject</param>
        public void OnEquipmentMounted(MountLocation location, GameObject mountedObj)
        {
            if (currentTask == UserTask.None)
            {
                Debug.LogError("Trying to mount an item without a task!");
                return;
            }

            MountingTask mountingTask = mountingTaskMap[currentTask];
            mountingTask.SelectedLocation = location;
            mountingTask.SelectedMountable = location.MountedItem;
            mountingTask.MountedObjRef = mountedObj;

            completedMountingTasks.Add(currentTask);
            taskCompleted?.Invoke(currentTask);
            currentTask = UserTask.None;
        }

        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.redoButtonPressed"/>
        /// </summary>
        public void OnMountRedo()
        {
            EnableTaskSpecificLocations(currentTask);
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
