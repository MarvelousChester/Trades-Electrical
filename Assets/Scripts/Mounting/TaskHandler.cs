using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class TaskHandler : MonoBehaviour
    {
        [SerializeField] private UnityEvent showEquipmentSelectionMenu = new();
        [SerializeField] private EquipmentMounter mounter;
        [SerializeField] private GameObject locationMarker;

        private readonly Dictionary<UserTask, MountingTask> mountingTaskMap = new();
        private readonly HashSet<UserTask> completedMountingTasks = new();
        private MountLocation[] mountLocations;
        private UserTask currentTask = UserTask.None;
        private Mountable mountable = Mountable.None;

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
            EnableTaskSpecificLocations(currentTask);
        }

        public void OnMountableSelection(Mountable selectedMountable)
        {
            mountable = selectedMountable;
            mounter.Mountable = mountable;

            MountingTask mountingTask = mountingTaskMap[currentTask];
            foreach (MountLocation mountLoc in mountingTask.LocationOptions)
            {
                if (mountLoc.MountedItem == Mountable.None)
                {
                    mountLoc.SpawnOptionMarker(locationMarker, mountable);
                }
            }
        }

        public void OnIncompleteEquipmentSelection()
        {
            currentTask = UserTask.None;
            HideAllMountLocations();
        }

        private void OnEquipmentMounted(MountLocation location, GameObject mountedObj)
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
            currentTask = UserTask.None;

            HideAllMountLocations();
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

        private void HideAllMountLocations()
        {
            foreach (MountLocation location in mountLocations)
            {
                location.Enable(false);
            }
        }
    }
}
