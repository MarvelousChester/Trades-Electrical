using System.ComponentModel;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

namespace VARLab.TradesElectrical
{
    public class TaskSelectionMenuController : WorkflowSelectionMenuController
    {
        // Identifiers
        private const string SelectAndMountBoxesButtonId = "BtnSelectAndMountBoxes";
        private const string RunSupplyCableButtonId = "BtnRunSupplyCable";
        private const string InstallDevicesButtonId = "BtnInstallDevices";

        // UI Elements
        private Button selectAndMountBoxesButton;
        private Button runSupplyCableButton;
        private Button installDevicesButton;

        // Do these need to be exposed as serialized fields? Can they be injected from another controller?
        [Description("NOTE: This is information only used during updating not initialization")]
        [Header("Total Tasks Numbers")]
        public int TotalMountingTasks;

        public int TotalSupplyCableTasks;
        public int TotalDeviceInstallationTasks;


        // Context-specific Events

        [Header("Task Selection Menu Events")] [FormerlySerializedAs("selectAndMountBoxesButtonPressed")]
        public UnityEvent SelectAndMountBoxesButtonPressed = new();

        [FormerlySerializedAs("runSupplyCableButtonPressed")]
        public UnityEvent RunSupplyCableButtonPressed = new();

        [FormerlySerializedAs("installDevicesButtonPressed")]
        public UnityEvent InstallDevicesButtonPressed = new();

        // Start is called in the parent class

        protected override void ConfigureWorkflowButtons()
        {
            selectAndMountBoxesButton = Root.Q<Button>(SelectAndMountBoxesButtonId);
            selectAndMountBoxesButton.clicked += () =>
            {
                HandleWorkflowButtonClick(selectAndMountBoxesButton, SelectAndMountBoxesButtonPressed);
            };
            
            SetSelectAndMountBtnState(true);
            SetMountingCompleteTasksNum();

            runSupplyCableButton = Root.Q<Button>(RunSupplyCableButtonId);
            runSupplyCableButton.clicked += () =>
            {
                HandleWorkflowButtonClick(runSupplyCableButton, RunSupplyCableButtonPressed);
            };
            
            SetRunSupplyCableBtnState(false);
            SetSupplyCableCompletedTasksNum();

            installDevicesButton = Root.Q<Button>(InstallDevicesButtonId);
            installDevicesButton.clicked += () =>
            {
                HandleWorkflowButtonClick(installDevicesButton, InstallDevicesButtonPressed);
            };
            
            // This is only to test the connection between the Task Selection Menu and the
            // new Device Selection Menu.
            // TODO:
            // Revert to false when done testing. 
            SetInstallDevicesBtnState(false);
            SetDevicesCompletedTasksNum();
        }


        // Set Button States

        public void SetSelectAndMountBtnState(bool state)
        {
            selectAndMountBoxesButton.SetEnabled(state);
        }

        public void SetRunSupplyCableBtnState(bool state)
        {
            runSupplyCableButton.SetEnabled(state);
        }

        public void SetInstallDevicesBtnState(bool state)
        {
            installDevicesButton.SetEnabled(state);
        }

        // Button Status Checks

        public bool IsSelectAndMountBoxesBtnEnabled()
        {
            return selectAndMountBoxesButton.enabledSelf;
        }

        public bool IsSupplyCableBtnEnabled()
        {
            return runSupplyCableButton.enabledSelf;
        }

        public bool IsInstallDevicesBtnEnabled()
        {
            return installDevicesButton.enabledSelf;
        }

        // Update Task Count Labels
        public void SetMountingCompleteTasksNum(int tasksCompleted = 0)
        {
            SetButtonCompletedTaskCount(selectAndMountBoxesButton, tasksCompleted, TotalMountingTasks);
        }

        public void SetSupplyCableCompletedTasksNum(int tasksCompleted = 0)
        {
            SetButtonCompletedTaskCount(runSupplyCableButton, tasksCompleted, TotalSupplyCableTasks);
        }

        public void SetDevicesCompletedTasksNum(int tasksCompleted = 0)
        {
            SetButtonCompletedTaskCount(installDevicesButton, tasksCompleted, TotalDeviceInstallationTasks);
        }

        // Update Button Status

        public void SetMountingTaskBtnStatus(WorkflowStatus status)
        {
            SetButtonStatus(selectAndMountBoxesButton, status);
        }

        public void SetSupplyTaskBtnStatus(WorkflowStatus status)
        {
            SetButtonStatus(runSupplyCableButton, status);
        }

        public void SetDeviceInstallBtnStatus(WorkflowStatus status)
        {
            SetButtonStatus(installDevicesButton, status);
        }
    }
}