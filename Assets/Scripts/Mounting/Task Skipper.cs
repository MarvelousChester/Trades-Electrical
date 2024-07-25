///
/// Purpose: This is a script that skips parts of the workflow and gets the end goal of each.
///
#if UNITY_EDITOR
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace VARLab.TradesElectrical
{
    public class TaskSkipper : MonoBehaviour
    {

        [field: SerializeField] public bool SkipBoxMountTask;
        [field: SerializeField] public bool SkipSupplyCableToBoxesTasks;
        [SerializeField] private GameObject locationMarker;
        
        // UI Controller for tasks
        [field: SerializeField]
        public TaskSelectionMenuController TaskSelectionMenuController { get; private set; }        
        
        [field: SerializeField] 
        public TaskHandler TaskHandler { get; private set; }
        
        [field: Header("Mountable Tasks")]

        [field: SerializeField]
        public BoxMountingTask FanBoxTask { get; private set; }
        [field: SerializeField]
        public BoxMountingTask LightBoxTask { get; private set; }
        [field: SerializeField]
        public BoxMountingTask OutletBoxTask { get; private set; }
        [field: SerializeField]
        public BoxMountingTask GangBoxTask { get; private set; }
        
        [field: Header("Events")]
        [field: SerializeField]
        private UnityEvent<MountableName, MountLocation> MountMountable = new();

        [field: SerializeField]
        private UnityEvent<Mountable> MountCable = new();     
        
        [field: SerializeField]
        private UnityEvent<CableMountingTask> UpdateCurrentSupplyCable = new();

        [field: SerializeField]
        private UnityEvent BoxMountingWorkflowCompleted = new ();
        
        private int mountablesPlacedCount = 0;
        private int cablesPlacedCount = 0;
        
        [field: Header("Mountable Tasks")]
        
        [field: SerializeField]
        public CableMountingTask ConnectFanToGangBox{ get; private set; } 
        [field: SerializeField]
        public CableMountingTask ConnectMountCableHomeRunToGangBox{ get; private set; }
        [field: SerializeField]
        public CableMountingTask ConnectOutletHomeRunToGangBox{ get; private set; }
        [field: SerializeField]
        public CableMountingTask ConnectLightToGangBox{ get; private set; }
        // Complete Task
        
        IEnumerator Start()
        {
            yield return new WaitForSeconds(1f);
            if (SkipBoxMountTask)
            {
                CompleteSelectAndMountTasks();
            }
            if(SkipSupplyCableToBoxesTasks)
            {
                CompleteSupplyCableToBoxesTasks();
            }
        }
        
        private void CompleteSupplyCableToBoxesTasks()
        {   
            PlaceCable(ConnectFanToGangBox);
            PlaceCable(ConnectMountCableHomeRunToGangBox);
            PlaceCable(ConnectOutletHomeRunToGangBox);
            PlaceCable(ConnectLightToGangBox);
            
        }

        private void PlaceCable(CableMountingTask task)
        {
            UpdateCurrentSupplyCable?.Invoke(task);
            CableMountingTask mountingTask = task;
            mountingTask.SelectedMountable = task.CorrectMountable;
            TaskHandler.MountedObjectMap.Add(task.CorrectMountable, mountingTask);
            MountCable?.Invoke(task.CorrectMountable);
            cablesPlacedCount += 1;
        }
        
        private void CompleteSelectAndMountTasks()
        {
            placeMountables(FanBoxTask);
            placeMountables(LightBoxTask);
            placeMountables(OutletBoxTask);
            placeMountables(GangBoxTask);
            UpdateUI();
            BoxMountingWorkflowCompleted?.Invoke();
        }

        private void placeMountables(BoxMountingTask task)
        {
            MountLocation location =  task.CorrectLocation;
            location.Enable(true);
            location.SpawnOptionMarker(locationMarker, task.CorrectMountable);
            MountMountable?.Invoke(task.CorrectMountable, task.CorrectLocation);
            
            BoxMountingTask mountingTask = task;
            mountingTask.SelectedLocation = location;
            mountingTask.SelectedMountable = location.MountedItem;
            TaskHandler.MountedObjectMap.Add(location.MountedItem, mountingTask);
            location.DestroyMarker();
            mountablesPlacedCount += 1;
            
        }

        private void UpdateUI()
        {
  
            TaskSelectionMenuController.UpdateMountingCompleteTasksNum(mountablesPlacedCount);
            TaskSelectionMenuController.UpdateMountingTaskBtnStatus(TaskListStatus.Complete);
            TaskSelectionMenuController.SetSelectAndMountBtnEnabled(false);

            TaskSelectionMenuController.UpdateSupplyTaskBtnStatus(TaskListStatus.InProgress);
            TaskSelectionMenuController.SetSupplyCableBtnEnabled(true);
        }

    }
}

#endif