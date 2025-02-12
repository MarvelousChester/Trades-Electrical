using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using VARLab.TradesElectrical;

namespace VARLab.DeveloperTools
{

    public class TaskSkippingCommand : MonoBehaviour, ICommand
    {
        protected const string BoxMountableTaskName = "boxes";
        protected const string KeywordSkip = "skip";
        protected const string KeywordSkipShort = "s";
        protected const string KeywordEnable = "enable";
        protected const string KeywordEnableShort = "e";

        public enum MountingTask
        {
            None = -1,           // For invalid task
            Boxes = 1,
            Cables = 2,
            Devices = 3,
            CircuitTesting = 4 // For circuit testing debugging purposes only
        }
        
        public string Name => "task";

        public string Usage => $"{Name} [ {KeywordSkip} | {KeywordEnable } ] <int task_number> | <string task_name>";

        public string Description => "Skips tasks based on the provided name or integer identifier. Options: Boxes (1), Cables (2), Devices (3), CircuitTesting (4)";

        [Header("Resources")]
        public TaskSelectionMenuController TaskMenu;

        [Header("Events")]
        public UnityEvent SkipBoxMountingTask = new();
        public UnityEvent SkipTerminationTask = new();
        
        public void Start()
        {
            if (CommandInterpreter.Instance == null) { return; }
            CommandInterpreter.Instance?.Add(this);
        }
        
        /// <summary>
        ///     Main entry point for the 'Tasks' command
        /// </summary>
        /// <param name="e">
        ///     EventArgs which stores the command-line arguments and handles the response string 
        /// </param>
        /// <returns>
        ///     Boolean indicating whether the command was executed successfully.
        /// </returns>
        public bool Execute(CommandEventArgs e)
        {
            if (e.Args.Length < 3) { return false; }

            switch (e.Args[1])
            {
                case KeywordSkip:
                case KeywordSkipShort:
                    return SkipTask(e.Args[2..], out e.Response);
                case KeywordEnable:
                case KeywordEnableShort:
                    return EnableTaskOption(e.Args[2..], out e.Response);
                default:
                    e.Response = this.ErrorResponse();
                    return false;
            }
        }

        /// <summary>
        ///     Determines which tasks to skip based on the command given with option of an int or string
        /// </summary>
        /// <param name="options"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        public bool SkipTask(string[] options, out string response)
        {
            response = $"Error attempting to skip task: {string.Join(" ", options)}";

            MountingTask task = GetTask(options);

            switch (task)
            {
                case MountingTask.Boxes:
                    SkipBoxMountingTask?.Invoke();
                    response = "Box Mounting Task Skipped";
                    return true;
                case MountingTask.Cables:
                    SkipTerminationTask?.Invoke();
                    response = "Cable tasks not yet skippable";
                    return false;
                case MountingTask.Devices:
                    response = "Device tasks not yet skippable";
                    return false;
                default:
                    return false;
            }
        }

        public bool EnableTaskOption(string[] options, out string response)
        {
            response = $"Error attempting to enable task option: {string.Join(" ", options)}.\n {this.ErrorResponse()}";

            MountingTask task = GetTask(options);

            string fieldName;

            switch (task)
            {
                case MountingTask.Boxes:
                    fieldName = "selectAndMountBoxesButton";
                    break;
                case MountingTask.Cables:
                    fieldName = "runSupplyCableButton";
                    break;
                case MountingTask.Devices:
                    fieldName = "installDevicesButton";
                    break;
                case MountingTask.CircuitTesting:
                    fieldName = "circuitTestingButton";
                    break;
                default:
                    return false;
            }

            // Uses System.Reflection to find the private Button field and enable it
            if (typeof(TaskSelectionMenuController)
                .GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance)
                .GetValue(TaskMenu) is Button button)
            {
                button.SetEnabled(true);
                response = $"Enabled task menu option: {task}";
                return true;
            }
            response += "\n\nReflection was not successful.";
            return false;
        }


        protected static MountingTask GetTask(string[] options)
        {
            string taskInput = string.Join(" ", options).Trim().ToLower();

            return int.TryParse(taskInput, out int taskNumber)
                ? (MountingTask)taskNumber
                : TryParseTaskName(taskInput);
        }

        protected static MountingTask TryParseTaskName(string task)
        {
            if (task.Equals(MountingTask.Boxes.ToString().ToLower()))
            {
                return MountingTask.Boxes;
            }
            else if (task.Equals(MountingTask.Cables.ToString().ToLower()))
            {
                return MountingTask.Cables;
            }
            else if (task.Equals(MountingTask.Devices.ToString().ToLower()))
            {
                return MountingTask.Devices;
            }
            else if (task.Equals(MountingTask.CircuitTesting.ToString().ToLower()))
            {
                return MountingTask.CircuitTesting;
            }

            return MountingTask.None;
        }
    }
}
