using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class TaskHandler : MonoBehaviour
    {
        [SerializeField] private UnityEvent showEquipmentSelectionMenu = new();
        [SerializeField] private EquipmentMounter mounter;

        private readonly Dictionary<UserTask, MountingTask> mountingTaskMap = new();
        private readonly HashSet<UserTask> completedMountingTasks = new();
        private MountLocation[] mountLocations;
        private UserTask currentTask = UserTask.None;

        private void Awake()
        {
            mountLocations =
                FindObjectsByType<MountLocation>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            HideAllMountLocations();

            MountingTask[] tasks =
                FindObjectsByType<MountingTask>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (MountingTask task in tasks)
            {
                mountingTaskMap.Add(task.UserTask, task);
            }
        }

        private void OnEnable()
        {
            mounter.Mounted += OnEquipmentMounted;
        }

        private void OnDisable()
        {
            mounter.Mounted -= OnEquipmentMounted;
        }

        public void OnMountingTaskClick(int taskValue)
        {
            HideAllMountLocations();

            currentTask = (UserTask)taskValue;
            if (completedMountingTasks.Contains(currentTask))
            {
                Debug.LogWarning($"Task: {currentTask} already completed!");
                return;
            }
            showEquipmentSelectionMenu?.Invoke();
            DisplayTaskSpecificLocations(currentTask);
        }

        public void OnIncompleteEquipmentSelection()
        {
            currentTask = UserTask.None;
            HideAllMountLocations();
        }

        private void OnEquipmentMounted(MountLocation location)
        {
            if (currentTask == UserTask.None)
            {
                Debug.LogError("Trying to mount an item without a task!");
                return;
            }

            mountingTaskMap[currentTask].SelectedLocation = location;
            mountingTaskMap[currentTask].SelectedMountable = location.MountedItem;
            completedMountingTasks.Add(currentTask);
            currentTask = UserTask.None;

            HideAllMountLocations();
        }

        private void DisplayTaskSpecificLocations(UserTask task)
        {
            MountingTask mountingTask = mountingTaskMap[task];
            foreach (MountLocation mountPoint in mountingTask.LocationOptions)
            {
                if (mountPoint.MountedItem == Mountable.None)
                {
                    mountPoint.Display(true);
                }
            }
        }

        private void HideAllMountLocations()
        {
            foreach (MountLocation location in mountLocations)
            {
                location.Display(false);
            }
        }
    }
}
