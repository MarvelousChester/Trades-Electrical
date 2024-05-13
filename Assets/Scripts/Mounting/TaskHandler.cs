using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class TaskHandler : MonoBehaviour
    {
        [SerializeField] private GameObject locationMarker;

        [Header("Events")]
        [SerializeField] private UnityEvent showEquipmentSelectionMenu = new();
        [SerializeField] private UnityEvent<Task> taskStarted = new();
        [SerializeField] private UnityEvent<Task> taskCompleted = new();
        [SerializeField] private UnityEvent<MountableType> mountableUpdated = new();
        [SerializeField] private UnityEvent<MountingTask, MountableType> swapMountable = new();

        public Task CurrentTask { get; private set; } = Task.None;
        // Even though MountingTask also has a reference to the mounted Mountable, this
        // dictionary is defined for faster access to mounting tasks via Mountable references
        public Dictionary<Mountable, MountingTask> MountedObjectMap { get; } = new();

        private readonly Dictionary<Task, MountingTask> mountingTaskMap = new();
        private readonly HashSet<Task> completedMountingTasks = new();

        private bool isEditingInProgress = false;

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
            CurrentTask = (Task)taskValue;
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
        public void OnMountableSelected(MountableType selectedMountableType)
        {
            MountingTask mountingTask = mountingTaskMap[CurrentTask];

            if (isEditingInProgress)
            {
                swapMountable?.Invoke(mountingTask, selectedMountableType);
                return;
            }

            mountableUpdated?.Invoke(selectedMountableType);
            SpawnLocationMarkers(selectedMountableType);
        }

        /// <summary>
        /// Invoked by <see cref="ItemSelectionMenuController.menuClosed"/>
        /// </summary>
        public void OnIncompleteEquipmentSelection()
        {
            CurrentTask = Task.None;
        }

        /// <summary>
        /// Invoked by <see cref="EquipmentMounter.mountingFinalized"/>
        /// </summary>
        /// <param name="location">Mounted location</param>
        /// <param name="mountedObj">Reference to the mounted Mountable</param>
        public void OnEquipmentMounted(MountLocation location, Mountable mountedObj)
        {
            if (CurrentTask == Task.None)
            {
                Debug.LogError("Trying to mount an item without a task!");
                return;
            }

            MountingTask mountingTask = mountingTaskMap[CurrentTask];
            mountingTask.SelectedLocation = location;
            mountingTask.SelectedMountable = mountedObj;

            completedMountingTasks.Add(CurrentTask);
            MountedObjectMap[mountedObj] = mountingTask;

            taskCompleted?.Invoke(CurrentTask);
            CurrentTask = Task.None;
            isEditingInProgress = false;
        }

        /// <summary>
        /// Invoked by <see cref="ConfirmSelectionMenuController.redoButtonPressed"/>
        /// </summary>
        public void OnMountRedo()
        {
            EnableTaskSpecificLocations(CurrentTask);
        }

        public void OnMountableMove(MountingTask task)
        {
            isEditingInProgress = true;
            mountableUpdated?.Invoke(task.SelectedMountable.Type);

            CurrentTask = task.UserTask;
            EnableTaskSpecificLocations(CurrentTask);

            task.SelectedLocation.MountedItem = MountableType.None;
            task.SelectedLocation = null;
            Destroy(task.SelectedMountable.transform.parent.gameObject);

            SpawnLocationMarkers(task.SelectedMountable.Type);
        }

        public void OnMountableReplace(MountingTask task)
        {
            isEditingInProgress = true;
            CurrentTask = task.UserTask;
            showEquipmentSelectionMenu?.Invoke();
        }

        private void SpawnLocationMarkers(MountableType mountableType)
        {
            MountingTask mountingTask = mountingTaskMap[CurrentTask];
            foreach (MountLocation mountLoc in mountingTask.LocationOptions)
            {
                if (mountLoc.MountedItem == MountableType.None)
                {
                    mountLoc.SpawnOptionMarker(locationMarker, mountableType);
                }
            }
        }

        private void EnableTaskSpecificLocations(Task task)
        {
            MountingTask mountingTask = mountingTaskMap[task];
            foreach (MountLocation mountLoc in mountingTask.LocationOptions)
            {
                if (mountLoc.MountedItem == MountableType.None)
                {
                    mountLoc.Enable(true);
                }
            }
        }
    }
}
